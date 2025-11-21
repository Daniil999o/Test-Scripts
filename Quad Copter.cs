using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class QuadCopter : FollowingEnemy
{
    [Header("General")]
    [SerializeField] private bool active = true;

    [Space]
    
    [Header("Movement Settings")]
    [SerializeField] private float acceleration = 6f;
    [SerializeField] private float deceleration = 20f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float rotSpeed = 6f;

    [Space]
    
    [Header("Flying")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float flyHeight = 50f;
    [SerializeField] private float flyHeightAboveTank = 12f;
    [SerializeField] private float heightAdjustmentFactor = 4f;

    [Space]

    [Header("Bomb")]
    [SerializeField] private AudioClip bombClip;
    [SerializeField] private float distanceToBomb = 5f;
    [SerializeField] private Rigidbody grenade;
    [SerializeField] private Transform grenadePoint;
    [SerializeField] private GameObject grenadeObject;
    [SerializeField] private float grenadeForce = 10f;

    [Space]
    
    [Header("Audio")]
    [SerializeField] private AudioSource engineSource;

    [Space]

    [Header("Propellers")]
    [SerializeField] private float propellerSpeed = 50f;
    [SerializeField] private Transform[] propellers;

    [Space]

    [Header("Lighting")]
    [SerializeField] private Light[] lights;

    private Transform _transform;
    private Rigidbody _rigidbody;
    private Transform _tankT;

    private Vector3 _startPoint;
    private bool _bombDropped;

    private float _waitTimer;

    private bool _startDropping;

    private float _myHeight;
    private float _myHeightSmooth;

    private float _myDistance;

    private IEnumerator _waitDropCoroutine;

    private void Awake() {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody>();
        
        _tankT = FindFirstObjectByType<Tank>().transform;
    }

    private void Start() {
        _startPoint = _transform.position;
        engineSource.Play();

        _myHeight = flyHeight;
    }

    private void Update() {
        if (_waitTimer > 0f) _waitTimer -= Time.deltaTime;
        
        UpdateEnginePitch();
        
        if (!active) return;
        
        _myHeightSmooth = Mathf.Lerp(_myHeightSmooth, _myHeight, 5f * Time.deltaTime);
        
        RotatePropellers();
    }
    
    private void FixedUpdate() {
        if (!active) return;

        UpdateDistance();

        if (_waitTimer <= 0f) {
            if (!_bombDropped)
                MoveToTank();
            else
                ReturnToStart();
        }

        AdjustHeight();
    }

    private void UpdateDistance() {
        if (!_tankT) return;
        
        Vector3 myPos = _transform.position;
        myPos.y = _tankT.position.y;

        _myDistance = Vector3.Distance(myPos, _tankT.position);
    }

    private void MoveToTank() {
        if (!_tankT) return;
        
        Vector3 direction = (_tankT.position - _transform.position).normalized;
        direction.y = 0;
        
        RotateTowards(direction);
        
        if (_myDistance > distanceToBomb) {
            MoveForward();
        } else {
            DropBomb();
        }
    }

    private void MoveForward() {
        Vector3 currentVelocity = _rigidbody.velocity;
        float currentSpeed = currentVelocity.magnitude;
        
        if (currentSpeed == 0 || Vector3.Dot(currentVelocity.normalized, _transform.forward) < 0) {
            if (currentSpeed < maxSpeed) {
                _rigidbody.AddRelativeForce(Vector3.forward * acceleration, ForceMode.Acceleration);
            }
        } else {
            if (currentSpeed > maxSpeed) {
                Vector3 forwardComponent = Vector3.Dot(currentVelocity.normalized, _transform.forward) * _transform.forward;
                _rigidbody.AddRelativeForce(-forwardComponent.normalized * deceleration, ForceMode.Acceleration);
            } else {
                _rigidbody.AddRelativeForce(Vector3.forward * acceleration, ForceMode.Acceleration);
            }
        }
        
        if (currentSpeed > 0) {
            Vector3 forwardComponent = Vector3.Dot(currentVelocity.normalized, _transform.forward) * _transform.forward;
            Vector3 sideComponent = currentVelocity - forwardComponent;

            if (sideComponent.magnitude > 0) {
                _rigidbody.AddForce(-sideComponent.normalized * deceleration, ForceMode.Acceleration);
            }
        }
    }
    
    private void RotateTowards(Vector3 targetDirection) {
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, targetRotation, rotSpeed * Time.deltaTime));
    }

    private void AdjustHeight() {
        if (Physics.Raycast(_rigidbody.position, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundLayers)) {
            float heightAboveGround = hit.point.y;
            float targetHeight = heightAboveGround + _myHeightSmooth;
            float currentHeight = _rigidbody.position.y;
            
            if (currentHeight >= targetHeight) return;

            float heightDifference = targetHeight - currentHeight;

            float adjustmentForce = heightDifference * heightAdjustmentFactor;

            _rigidbody.AddForce(Vector3.up * adjustmentForce, ForceMode.Acceleration);
        }
    }

    private void DropBomb() {
        if (_startDropping) return;

        _startDropping = true;

        _myHeight = flyHeightAboveTank;
        
        if (_waitDropCoroutine != null) StopCoroutine(_waitDropCoroutine);

        _waitDropCoroutine = IE_WaitBombDrop();
        StartCoroutine(_waitDropCoroutine);
    }
    
    private void DropBombNow() {
        if (_bombDropped) return;
        
        _bombDropped = true;
        
        bombClip.ShotFx(_transform.position, AudioSourceExtensions.NormalFxPreset);
        
        Rigidbody grenadeInstance = Instantiate(grenade, grenadePoint.position, grenadePoint.rotation);
        grenadeInstance.AddForce(Vector3.down * grenadeForce, ForceMode.Impulse);
        
        grenadeObject.SetActive(false);

        _waitTimer = 2f;

        _myHeight = flyHeight;
        
        Destroy(gameObject, 10f);
    }

    private IEnumerator IE_WaitBombDrop() {
        print("Bomb Dropping");
        
        yield return new WaitForSeconds(Random.Range(5f, 10f));

        while (_myDistance > distanceToBomb) yield return new WaitForSeconds(0.5f);
        
        DropBombNow();
    }

    private void ReturnToStart() {
        Vector3 direction = (_startPoint - _transform.position).normalized;
        direction.y = 0;

        RotateTowards(direction);
        
        if (Vector3.Distance(_transform.position, _startPoint) > 1f) {
            MoveForward();
        } else {
            active = false;
        }
    }

    private void RotatePropellers() {
        float rotationSpeed = _rigidbody.velocity.magnitude * propellerSpeed;

        foreach (Transform propeller in propellers)
            propeller.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }

    private void UpdateEnginePitch() {
        engineSource.volume = active ? 1f : 0f;

        if (lights.Length > 0 && lights[0].enabled) {
            foreach (var x in lights) x.enabled = false;
        }
        
        if (!active)
            return;

        if (lights.Length > 0 && !lights[0].enabled) {
            foreach (var x in lights) x.enabled = true;
        }
        
        engineSource.pitch = Mathf.Clamp(1 + _rigidbody.velocity.magnitude / maxSpeed, 1f, 2f);
    }

    public override void StartFollowing() {
        EnemiesVoices.Instance.PlayDrone();
        EnableActive();
    }

    public override void StartFollowingSilent(float timer) {
        Invoke(nameof(EnableActive), timer);
    }

    private void EnableActive() {
        active = true;
    }
}