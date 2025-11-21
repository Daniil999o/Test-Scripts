using TMPro;
using UnityEngine;
using System.Collections;

public class AviationForce : MonoBehaviour
{
    [SerializeField] private Camera aviationCamera;
    [SerializeField] private GameObject aviationHud;

    public Camera Camera => aviationCamera;

    [Space]

    [SerializeField] private float maxDistanceOverGround = 50f;

    [Space]

    [SerializeField] private RTC_TankController tankController;

    [Space]

    [SerializeField] private float moveSpeed = 4f;

    [Space]

    [SerializeField] private RTC_Projectile aviationBomb;
    [SerializeField] private Transform bombPoint;

    [Space]

    [SerializeField] private RTC_UIDragController aimDrag;
    [SerializeField] private GameObject aviationMoveSound;

    [Space]

    [SerializeField] private YG_StoryPromptGroup[] dropGroups;
    [SerializeField] private AudioClip sirenClip;
    [SerializeField] private AudioClip dropClip;
    [SerializeField] private TMP_Text dropInfo;
    [SerializeField] private GameObject controlsUI;

    private bool _startBomb;
    
    private Transform _camera;

    private bool _aviation;

    private bool _isMobile;

    private void Awake() {
        _camera = aviationCamera.transform;
        _isMobile = YG_Provider.IsMobile;

        aviationCamera.orthographicSize = 50f;
        
        StopAviation();
        aviationMoveSound.SetActive(false);
    }
    
    public void StartAviation() {
        CameraDisabler.Instance.DisableAll();

        _aviation = true;
        aviationHud.SetActive(true);
        
        aviationCamera.gameObject.SetActive(true);

        tankController.canControl = false;
        
        _camera.position = tankController.transform.position;
        dropInfo.text = "";
        controlsUI.SetActive(true);
        aviationMoveSound.SetActive(false);
    }

    private void StopAviation() {
        dropInfo.text = "";
        controlsUI.SetActive(true);
        
        aviationHud.SetActive(false);
        _aviation = false;
        
        aviationCamera.gameObject.SetActive(false);

        tankController.canControl = true;
        aviationMoveSound.SetActive(false);
    }

    public void StartStopAviation() {
        if (_startBomb) return;
        
        if (CameraDisabler.Instance.SlowMotionEnabled) return;
        
        if (_aviation) {
            StopAviation();
            CameraDisabler.Instance.DisableSlowMotion();
        } else {
            StartAviation();
        }
    }

    private void Update() {
        if (_startBomb) return;
        
        if (Input.GetKeyDown(KeyCode.M) && !_isMobile) StartStopAviation();
        
        if (!_aviation || YG_GameMenu.Paused) return;

        Vector3 dir;

        if (_isMobile)
            dir = new Vector3(-aimDrag.Horizontal, 0f, -aimDrag.VerticalInput) * 5f * YG_GameSettings.SensitivityCached;
        else
            dir = new Vector3(-Input.GetAxis("Horizontal"), 0f, -Input.GetAxis("Vertical"));

        _camera.Translate(_camera.TransformDirection(dir) * moveSpeed *
                          Time.deltaTime
        );

        Vector3 pos = _camera.position;
        pos.y = GetY();

        _camera.position = pos;

        if (Input.GetKeyDown(KeyCode.Space)) Bomb();
        
        aviationMoveSound.SetActive(dir.magnitude > 0.1f);
    }

    private float GetY() {
        Ray ray = new Ray(_camera.position, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit))// && hit.collider.GetComponent<Terrain>())
            return hit.point.y + maxDistanceOverGround * 2f;

        return _camera.position.y;
    }

    public void Bomb() {
        if (_startBomb) return;
        
        YG_Provider.RewardedShow(_Bomb);
    }

    private void _Bomb() => StartCoroutine(IE_StartBomb());

    private IEnumerator IE_StartBomb() {
        YG_GameMenu.LockCursor = true;
        
        if (_startBomb) yield break;
        
        aviationMoveSound.SetActive(false);
        
        _startBomb = true;
        
        string dropInfoText = "СБРОС ЧЕРЕЗ";
        
        void SetText(int time) {
            dropInfo.text = $"{dropInfoText} <color=yellow>{time}</color>";
        }
        
        controlsUI.SetActive(false);
        
        YG_StoryTeller.Instance.PrintPrompt(dropGroups.Choice());

        dropInfo.text = "ПОДГОТАВЛИВАЕМ...";

        dropClip.PlayFx();
        
        yield return new WaitForSeconds(2f);
        
        SetText(3);
        sirenClip.PlayFx();
        yield return new WaitForSeconds(1f);
        SetText(2);
        sirenClip.PlayFx();
        yield return new WaitForSeconds(1f);
        SetText(1);
        sirenClip.PlayFx();
        yield return new WaitForSeconds(1f);

        dropInfo.text = "";
        
        controlsUI.SetActive(true);
        
        Instantiate(aviationBomb, bombPoint.position, bombPoint.rotation);
        StopAviation();

        _startBomb = false;
    }
}