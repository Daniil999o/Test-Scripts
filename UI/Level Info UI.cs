using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelInfoUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleInfo;
    [SerializeField] private TMP_Text descriptionInfo;
    [SerializeField] private Image avatarInfo;

    [Space]

    [SerializeField] private Sprite defaultAvatar;
    
    [Space]

    [SerializeField] private GameObject unlockedButton;
    [SerializeField] private GameObject unlockButton;
    [SerializeField] private GameObject lockedButton;

    [Space]

    [SerializeField] private Image backgroundImage;
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private Color lockedColor = Color.gray;

    private LevelInfo _levelInfo;
    private bool _unlocked;

    public void LaunchLevel() => YG_Provider.ShowAndDoAction(_LaunchLevel);

    private void _LaunchLevel() {
        LevelInfo.CurrentLevelInfo = _levelInfo;
        DifficultySelector.Instance.UpdateDifficultiesUI();
        DifficultySelector.Instance.SelectDifficulty(null);
        YG_GameMenu.Instance.EnableWindow("Difficulty");
        MainMenu.Instance.InvokeDifficulty();
    }

    public void UnlockLevel() => YG_Provider.RewardedShow(_UnlockLevel);

    private void _UnlockLevel() {
        int newId = _levelInfo.id;
        
        if (PlayerStat.UserLevel < newId)
            PlayerStat.UserLevel = newId;
        
        FindFirstObjectByType<LevelShows>(FindObjectsInactive.Include).UpdateLevels();
    }

    public void SetLevelInfo(LevelInfo levelInfo) {
        _levelInfo = levelInfo;
        _unlocked = PlayerStat.AllLevelsUnlocked || PlayerStat.UserLevel >= _levelInfo.id;

        titleInfo.text = _levelInfo.title;
        descriptionInfo.text = _unlocked ? _levelInfo.description : "???";
        avatarInfo.sprite = _levelInfo.avatar;

        bool canUnlock = _levelInfo.id == PlayerStat.UserLevel + 1;
        
        unlockedButton.SetActive(_unlocked);
        unlockButton.SetActive(!_unlocked || canUnlock);
        lockedButton.SetActive(!_unlocked && !canUnlock);

        backgroundImage.color = _unlocked || canUnlock ? unlockedColor : lockedColor;
    }
}