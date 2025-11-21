using TMPro;
using UnityEngine;

public class RadarUI : MonoBehaviour
{
    private static RadarUI _instance;

    public static RadarUI Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<RadarUI>();

            return _instance;
        }
    }

    [SerializeField] private TMP_Text radarTimerInfo;
    [SerializeField] private string radarText = "ВРЕМЯ ДО ОБНАРУЖЕНИЯ:";
    
    private float _currentTimer;
    private Radar _oldRadar;

    private void Awake() {
        radarTimerInfo.text = "";
    }
    
    public void SetRadarInfo(Radar radar, float timer, float time) {
        if (radar != _oldRadar && timer <= _currentTimer) return;

        _oldRadar = radar;
        _currentTimer = timer;

        float lastTime = time - timer;

        if (timer > 0f)
            radarTimerInfo.text = $"{radarText} <color=#B70000>{lastTime.ToString("0.0")}</color>";
        else
            radarTimerInfo.text = "";
    }
}