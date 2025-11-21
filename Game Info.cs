using TMPro;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;

public class GameInfo : MonoBehaviour
{
    [SerializeField] private string onSafeDieText = "БОЛЬШИНСТВО СОЮЗНИКОВ ПОГИБЛО";
    [SerializeField] private Health[] safeHealths;
    [SerializeField] private int aliveMinCount;
    [SerializeField] private EnemyFragments[] safeEnemies;
    
    [Space]
    
    [SerializeField] private int ammoType = 0;
    [SerializeField] private int ammoCount = 6;

    [Space]

    [SerializeField] private bool useLights;
    
    [Space]
    
    [SerializeField] private TMP_Text enemiesInfo;

    [Space]

    [SerializeField] private GameObject music;

    [Space]

    [SerializeField] private GameObject endLevelWindow;
    [SerializeField] private TimerEventsPlayer endEvents;
    [SerializeField] private AudioClip[] endClips;

    [Space]

    [SerializeField] private GameObject noAmmoLevelWindow;
    [SerializeField] private GameObject dieLevelWindow;
    [SerializeField] private GameObject customLevelEndWindow;
    [SerializeField] private TMP_Text customLevelEndInfo;
    [SerializeField] private AudioClip[] dieClips;

    [Space]

    [SerializeField] private UnityEvent onShoot;

    [Space]

    [SerializeField] private TMP_Text salaryInfo;

    public void TankGunShoot() {
        onShoot?.Invoke();
    }

    
    private Health[] _healths;
    private EnemyFragments[] _fragments;
    private StoryPart[] _storyParts;

    private bool _end;

    public bool IsEnd() => _end;

    public int HealthsCount =>
        _healths.Count(x => x && !safeHealths.Contains(x) && x.healthType == HealthType.Enemy && !x.Died) +
        _fragments.Count(x => x && !safeEnemies.Contains(x) && !x.Broken) +
        _storyParts.Count(x => x && !x.Broken);

    private int AliveSafeHealth => safeHealths.Count(x => !x.Died);

    
    public const float FragmentsLifeTime = 20f;
    
    private void Awake() {
        safeHealths = safeHealths.Where(x => x).ToArray();
        
        _healths = FindObjectsByType<Health>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        _fragments = FindObjectsByType<EnemyFragments>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        _storyParts = FindObjectsByType<StoryPart>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        foreach (var x in _healths) x.OnDie += UpdateHealths;
        foreach (var x in _fragments) x.OnBroken += UpdateHealths;
        foreach (var x in _storyParts) x.OnBroken += UpdateHealths;
        
        YG_GameMenu.ForbiddingPauseEvents.AddEvent(IsEnd);

        RTC_TankGunController gunController = FindFirstObjectByType<RTC_TankGunController>(FindObjectsInactive.Include);
        
        gunController.SetAmmo(ammoType, ammoCount);

        RTC_TankController tankController = FindFirstObjectByType<RTC_TankController>(FindObjectsInactive.Include);
        tankController.headLightsOn = useLights;
        
        UpdateHealths();
    }

    public void UpdateHealths() {
        int count = HealthsCount;
        
        enemiesInfo.text = $"Целей осталось: <color=#B70000>{HealthsCount}</color>";

        if (safeHealths.Length > 0 && AliveSafeHealth < aliveMinCount) {
            CustomEndLevel(onSafeDieText);
            return;
        }

        if (count <= 0) EndLevel();
    }

    public void SkipLevel() => YG_Provider.RewardedShow(_SkipLevel);

    private void _SkipLevel() {
        LevelInfo levelInfo = FindFirstObjectByType<CutsceneLoader>(FindObjectsInactive.Include).LevelInfo;
        
        int newId = (levelInfo ? levelInfo.id : 0) + 1;
        
        if (PlayerStat.UserLevel < newId)
            PlayerStat.UserLevel = newId;
        
        YG_GameMenu.Instance.NextSceneWithoutAd();
    }

    public void EndByAmmo() {
        Invoke(nameof(_EndByAmmo), 3f);
    }

    private void _EndByAmmo() {
        if (HealthsCount <= 0) return;
        
        if (_end) return;
        
        _end = true;

        if (music) {
            music.SetActive(false);
        } else {
            foreach (var x in FindObjectsByType<YG_MusicTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                x.gameObject.SetActive(false);
        }

        YG_GameMenu.Paused = true;
        
        YG_GameMenu.Instance.EnableWindow(noAmmoLevelWindow);
        
        dieClips.PlayFx();
    }

    private void EndLevel() {
        if (_end) return;
        
        endEvents.InvokeEvents();
    }

    public void OpenEndLevel() {
        if (_end) return;
        
        _end = true;
        
        if (music) {
            music.SetActive(false);
        } else {
            foreach (var x in FindObjectsByType<YG_MusicTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                x.gameObject.SetActive(false);
        }
        
        YG_GameMenu.Paused = true;
        
        YG_GameMenu.Instance.EnableWindow(endLevelWindow);
        
        endClips.PlayFx();

        LevelInfo levelInfo = FindFirstObjectByType<CutsceneLoader>(FindObjectsInactive.Include).LevelInfo;

        int salary = levelInfo ? levelInfo.salary : 0;
        
        PlayerStat.Money += salary;
        salaryInfo.text = $"+{salary} <sprite name=coin>";

        int newId = (levelInfo ? levelInfo.id : 0) + 1;
        
        if (PlayerStat.UserLevel < newId)
            PlayerStat.UserLevel = newId;
    }

    public void Die() {
        if (_end) return;
        
        _end = true;
        
        if (music) {
            music.SetActive(false);
        } else {
            foreach (var x in FindObjectsByType<YG_MusicTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                x.gameObject.SetActive(false);
        }

        YG_GameMenu.Paused = true;
        
        YG_GameMenu.Instance.EnableWindow(dieLevelWindow);
        
        dieClips.PlayFx();
    }
    
    public void CustomEndLevel(string reason) {
        if (_end) return;
        
        _end = true;
        
        if (music) {
            music.SetActive(false);
        } else {
            foreach (var x in FindObjectsByType<YG_MusicTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                x.gameObject.SetActive(false);
        }

        YG_GameMenu.Paused = true;

        customLevelEndInfo.text = $"{reason.ToUpper()}";
        YG_GameMenu.Instance.EnableWindow(customLevelEndWindow);
        
        dieClips.PlayFx();
    }
}