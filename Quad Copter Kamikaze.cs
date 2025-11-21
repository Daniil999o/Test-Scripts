using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class QuadCopterKamikaze : FollowingEnemy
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
    [SerializeField] private float heightAdjustmentFactor = 4f;

    [Space]

    [Header("Bomb")]
    [SerializeField] private AudioSource sirenSource;
    [SerializeField] private float distanceToLowHeight = 8f;
    [SerializeField] private Rigidbody grenade;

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
    
    private bool _bombDropped;

    private float _myHeight;
    private float _myHeightSmooth;

    private float _myDistance;

    private bool _collision;

    private bool _enableDestroyed;
    
    private void Awake() {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody>();
        
        _tankT = FindFirstObjectByType<Tank>().transform;
    }

    private void Start() {
        engineSource.Play();
    }

    private void Update() {
        UpdateEnginePitch();
        
        if (!active) return;
        
        _myHeightSmooth = Mathf.Lerp(_myHeightSmooth, _myHeight, 5f * Time.deltaTime);
        
        RotatePropellers();
    }
    
    private void FixedUpdate() {
        if (!active) return;

        UpdateDistance();
        
        MoveToTank();

        AdjustHeight();
    }

    private void UpdateDistance() {
        if (!_tankT) return;

        Vector3 pos = _transform.position;
        pos.y = _tankT.position.y;

        _myDistance = Vector3.Distance(pos, _tankT.position);

        _myHeight = _myDistance < distanceToLowHeight ? 0f : flyHeight;

        if (_myDistance < 10f && !_enableDestroyed) {
            _enableDestroyed = true;
            
            Invoke(nameof(ExplodeAt30), 5f);
        }
    }

    private void MoveToTank() {
        if (!_tankT) return;
        
        Vector3 direction = (_tankT.position - _transform.position).normalized;
        if (_myDistance > distanceToLowHeight)
            direction.y = 0f;
        
        RotateTowards(direction);
        MoveForward();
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

    private void OnCollisionEnter(Collision other) {
        if (_collision) return;

        if (other.gameObject.GetComponentInParent<Tank>()) {
            _collision = true;
            Invoke(nameof(Explode), Random.Range(2f, 4f));
        }
    }

    private void Explode() {
        if (_bombDropped) return;
        
        _bombDropped = true;
        
        Instantiate(grenade, _transform.position, Quaternion.identity);
        
        Destroy(gameObject);
    }

    private void ExplodeAt30() {
        if (!enabled) return;
        
        Explode();
    }

    private void RotatePropellers() {
        float rotationSpeed = _rigidbody.velocity.magnitude * propellerSpeed;

        foreach (Transform propeller in propellers)
            propeller.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }

    private void UpdateEnginePitch() {
        engineSource.volume = sirenSource.volume = active ? 1f : 0f;

        if (lights.Length > 0 && lights[0].enabled) {
            foreach (var x in lights) x.enabled = false;
        }
        
        if (!active)
            return;

        if (lights.Length > 0 && !lights[0].enabled) {
            foreach (var x in lights) x.enabled = true;
        }
        
        engineSource.pitch = Mathf.Clamp(1 + _rigidbody.velocity.magnitude / maxSpeed, 1f, 2f);
        sirenSource.pitch = Mathf.Clamp(1f * (5f / _myDistance), 0.2f, 1f);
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