using UnityEngine;
using UnityEngine.Events;

public class Parachute : MonoBehaviour
{
    [SerializeField] private RTC_TankController tankController;
    [SerializeField] private RTC_UIJoystickController joystickController;

    [Space]
    
    [SerializeField] private LayerMask raycastLayers;

    [Space]
    
    [SerializeField] private float parachuteDrag = 10f;
    [SerializeField] private float force = 5f;
    [SerializeField] private float controlSensitivity = 5f;

    [Space]

    [SerializeField] private Vector2 xMinMaxAngle = new Vector2(-10f, 10f);
    [SerializeField] private Vector2 zMinMaxAngle = new Vector2(-10f, 10f);

    [Space]

    [SerializeField] private UnityEvent onDeployEvent;


    private Rigidbody _tankRigidbody;
    private bool _isDeployed;
    private bool _isMobile;
    private Transform _transform;
    private TankTracks _tankTracks;
    private float _detachCheckTimer;

    private RTC_MainCamera _camera;

    private Optics _optics;


    private void Awake() {
        _isMobile = YG_Provider.IsMobile;
        _transform = transform;
        
        _tankTracks = FindFirstObjectByType<TankTracks>(FindObjectsInactive.Include);
        _camera = FindFirstObjectByType<RTC_MainCamera>(FindObjectsInactive.Include);

        _optics = FindFirstObjectByType<Optics>(FindObjectsInactive.Include);
    }

    private void Start() {
        _tankRigidbody = tankController.Rigid;
        tankController.canControl = true;
        DeployParachute();
    }

    private void Update() {
        if (!_isDeployed || YG_GameMenu.Paused) return;
        
        _camera.ResetLastInput();

        if (_detachCheckTimer > 0f)
            _detachCheckTimer -= Time.deltaTime;
        else {
            _detachCheckTimer = 0.1f;

            if (Physics.Raycast(_tankRigidbody.position, Vector3.down, 3f, raycastLayers, QueryTriggerInteraction.Ignore
                ))
                DetachParachute();
        }
    }

    private void FixedUpdate() {
        if (!_isDeployed || YG_GameMenu.Paused) return;

        float horizontalInput = _isMobile ? joystickController.Horizontal : Input.GetAxis("Horizontal");
        float verticalInput = _isMobile ? joystickController.VerticalInput : Input.GetAxis("Vertical");

        Vector3 dragDirection = new Vector3(horizontalInput, 0f, verticalInput);
        
        Vector3 controlTorque =
            new Vector3(verticalInput, horizontalInput, -horizontalInput * 2f) * controlSensitivity;
        
        _tankRigidbody.AddRelativeTorque(controlTorque * Time.fixedDeltaTime, ForceMode.VelocityChange);
        _tankRigidbody.AddRelativeForce(dragDirection * force * Time.fixedDeltaTime, ForceMode.Acceleration);
    }

    private void LateUpdate() {
        if (!_isDeployed || YG_GameMenu.Paused) return;

        Vector3 angles = _tankRigidbody.rotation.eulerAngles;
        angles.x = angles.x.ClampAngle(xMinMaxAngle);
        angles.z = angles.z.ClampAngle(zMinMaxAngle);
        
        _tankRigidbody.rotation = Quaternion.Euler(angles);
    }

    private void DeployParachute() {
        if (_isDeployed) return;
        
        _isDeployed = true;
        
        _tankRigidbody.drag = parachuteDrag;
        tankController.canControl = false;
        _tankTracks.activeTracks = false;
        _transform.SetParent(tankController.transform);

        _optics.FarModifier = 1.5f;
    }

    private void DetachParachute() {
        if (!_isDeployed) return;
        
        _transform.SetParent(null);
        _isDeployed = false;
        _tankRigidbody.drag = 0f;
        tankController.canControl = true;
        _tankTracks.activeTracks = true;

        _optics.FarModifier = 1f;
        
        _tankRigidbody.Sleep();
        _tankRigidbody.velocity = Vector3.zero;
        _tankRigidbody.angularVelocity = Vector3.zero;
        _tankRigidbody.WakeUp();
        
        onDeployEvent?.Invoke();
        
        Destroy(gameObject);
    }
}