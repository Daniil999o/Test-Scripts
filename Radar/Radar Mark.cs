using UnityEngine;

public class RadarMark : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRendererWorld;
    [SerializeField] private SpriteRenderer spriteRendererAir;

    private Transform _mainCamera;
    private Transform _aviationCamera;

    private Transform _worldT;
    private Transform _airT;

    private const float DistanceToShow = 100f;

    private float _timer;

    private Transform _player;
    
    private void Awake() {
        _player = FindFirstObjectByType<Tank>(FindObjectsInactive.Include).transform;
        _mainCamera = FindFirstObjectByType<RTC_MainCamera>(FindObjectsInactive.Include).cam.transform;
        _aviationCamera = FindFirstObjectByType<AviationForce>(FindObjectsInactive.Include).Camera.transform;

        _worldT = spriteRendererWorld.transform;
        _airT = spriteRendererAir.transform;
    }

    private void Update() {
        if (_timer > 0f) {
            _timer -= Time.deltaTime;
        } else {
            bool visible = Vector3.Distance(_player.position, _worldT.position) < DistanceToShow;
            _worldT.gameObject.SetActive(visible);
            _timer = 1f;
        }
    }

    private void LateUpdate() {
        _worldT.LookAt(_mainCamera);
        _airT.LookAt(_aviationCamera);
    }

    public void SetSprite(Sprite sprite, Color color) {
        spriteRendererWorld.sprite = spriteRendererAir.sprite = sprite;
        spriteRendererWorld.color = spriteRendererAir.color = color;
    }
}