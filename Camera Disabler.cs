using UnityEngine;

public class CameraDisabler : MonoBehaviour
{
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private SlowMotionCamera slowMotionCamera;

    [Space]

    [SerializeField] private GameObject[] hudHideWhenSlowMotion;
    [SerializeField] private CanvasGroup[] canvasGroupHideWhenSlowMotion;

    private static CameraDisabler _instance;

    public static CameraDisabler Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<CameraDisabler>();

            return _instance;
        }
    }

    public void DisableAll() {
        SlowMotionEnabled = true;
        slowMotionCamera.gameObject.SetActive(false);
    }

    public bool SlowMotionEnabled {
        get => slowMotionCamera.gameObject.activeSelf;
        set {
            mainCamera.SetActive(!value);
            slowMotionCamera.gameObject.SetActive(value);
            
            foreach (var x in hudHideWhenSlowMotion)
                x.SetActive(!value);
            foreach (var x in canvasGroupHideWhenSlowMotion)
                x.alpha = value ? 0f : 1f;
        }
    }

    private void Start() {
        DisableSlowMotion();
    }

    public SlowMotionCamera EnableSlowMotion(RTC_Projectile projectile) {
        SlowMotionEnabled = true;
        
        slowMotionCamera.StartFollowingProjectile(projectile);

        return slowMotionCamera;
    }

    public void DisableSlowMotion() => SlowMotionEnabled = false;
}