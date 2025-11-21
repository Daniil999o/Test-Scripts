using TMPro;
using UnityEngine;

public class Optics : MonoBehaviour
{
    [SerializeField] private Animator opticsAnimator;
    [SerializeField] private CanvasGroup crosshairGroup;

    [Space]

    [SerializeField] private Transform cameraPoint;

    [Space]

    [SerializeField] private float[] zoomValues = {
        50f, 30f, 20f, 10f, 5f, 2.5f, 1f
    };
    [SerializeField] private int zoomCurrentValue;
    

    [Space]
    
    [SerializeField] private AudioClip opticsInClip;
    [SerializeField] private AudioClip opticsOutClip;
    [SerializeField] private AudioClip opticsSlideClip;

    [Space]

    [SerializeField] private GameObject uiOptics;

    [SerializeField] private TMP_Text zoomInfo;

    private float _farModifier = 1f;

    public float FarModifier {
        get => _farModifier;
        set {
            _farModifier = value;
            UpdateFar();
        }
    }
    
    private RTC_MainCamera _mainCamera;
    private RTC_ProtectCameraFromWallClip _wallClip;

    private Camera _cam;

    private Transform _transform;
    
    private bool _enabledOptics;

    private float _currentFov;

    private Transform _oldParent;

    private Vector3 _oldPos;

    private RTC_MainCamera.CameraMode _oldCameraMode = RTC_MainCamera.CameraMode.ORBIT;

    private float _slideTimer;

    private bool _first = true;

    public static float OpticsSensitivity => Mathf.Clamp(_opticsSensitivity, 0.1f, 1.1f);
    private static float _opticsSensitivity = 1f;

    private OpticsAnimator _opticsAnimator;
    
    private void Awake() {
        _currentFov = 40f;

        var x = CameraDisabler.Instance;
        
        _transform = GetComponent<Transform>();
        
        _mainCamera = GetComponent<RTC_MainCamera>();
        _wallClip = GetComponent<RTC_ProtectCameraFromWallClip>();

        _cam = GetComponentInChildren<Camera>();

        _oldPos = _cam.transform.localPosition;

        _opticsAnimator = opticsAnimator.GetComponent<OpticsAnimator>();
        
        EnableOptics(false);
        UpdateFov();
    }
    
    public void EnableOptics(bool value) {
        _enabledOptics = value;
        
        _mainCamera.activeCamera = !_enabledOptics;
        _wallClip.enabled = !_enabledOptics;

        crosshairGroup.alpha = value ? 0f : 1f;
        
        opticsAnimator.SetBool("In", value);
        if (_opticsAnimator)
            _opticsAnimator.SetSilent(value);
        
        if (!_first)
            (value ? opticsInClip : opticsOutClip).PlayFx();

        if (value) {
            _oldCameraMode = _mainCamera.cameraMode;
            _mainCamera.ChangeCamera(RTC_MainCamera.CameraMode.FPS);
            
            _oldParent = _transform.parent;
            
            _transform.SetParent(cameraPoint);
            _transform.localPosition = Vector3.zero;
            _transform.localRotation = Quaternion.identity;

            _oldPos = _cam.transform.localPosition;
            
            _cam.transform.localPosition = Vector3.zero;
        } else {
            _transform.SetParent(_oldParent);

            _cam.transform.localPosition = _oldPos;

            _mainCamera.ChangeCamera(_oldCameraMode);
        }

        UpdateFar();

        _first = false;
        
        uiOptics.SetActive(_enabledOptics);
    }

    private void UpdateFar() {
        float far = _enabledOptics ? 500f : 200f;
        _cam.farClipPlane = Mathf.Clamp(far * _farModifier, 200f, 500f);
    }

    public void ChangeOptic() => EnableOptics(!_enabledOptics);

    private void Update() {
        if (YG_GameMenu.Paused) return;
        
        if (_slideTimer > 0f) _slideTimer -= Time.deltaTime;

        if (Input.GetButtonDown("Fire2") && !YG_Provider.IsMobile && !CameraDisabler.Instance.SlowMotionEnabled)
            ChangeOptic();
        
        if (!_enabledOptics) return;
        
        float scrollWheel = Input.GetAxis("Mouse ScrollWheel");

        if (scrollWheel < 0f && !YG_Provider.IsMobile && !CameraDisabler.Instance.SlowMotionEnabled)
            AddFov(+1);
        else if (scrollWheel > 0f && !YG_Provider.IsMobile && !CameraDisabler.Instance.SlowMotionEnabled)
            AddFov(-1);
    }

    private void LateUpdate() {
        if (!_enabledOptics) return;

        _cam.fieldOfView = _currentFov;
    }

    public void AddFov(float modifier) {
        if (_slideTimer > 0f) return;

        _slideTimer = 0.25f;
        
        // opticsAnimator.SetTrigger("Slide");
        
        Invoke(modifier > 0 ? nameof(PlusFov) : nameof(MinusFov), 0.05f);
        
        opticsSlideClip.PlayFx();
    }

    private void UpdateFov() {
        _opticsSensitivity = _currentFov / 60f;
        zoomInfo.text = $"{(int)(60f / _currentFov)}x";
    }

    private void PlusFov() {
        int index = zoomCurrentValue - 1;
        
        if (!zoomValues.InLength(index)) return;
        
        zoomCurrentValue = index;
        
        _currentFov = zoomValues[zoomCurrentValue];
        UpdateFov();
    }

    private void MinusFov() {
        int index = zoomCurrentValue + 1;
        
        if (!zoomValues.InLength(index)) return;
        
        zoomCurrentValue = index;
        _currentFov = zoomValues[zoomCurrentValue];
        UpdateFov();
    }
}