using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DifficultySelector : MonoBehaviour
{
    [SerializeField] private TMP_Text difficultyTitle;
    [SerializeField] private TMP_Text difficultyDescription;

    [Space]

    [SerializeField] private GameObject startButton;

    [Space]

    [SerializeField] private Transform difficultiesContent;
    [SerializeField] private DifficultyInfoUI difficultyInfoPrefab;
    [SerializeField] private DifficultyInfo[] difficultyInfos;

    private DifficultyInfo _difficultyInfo;

    private static DifficultySelector _instance;

    public static DifficultySelector Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<DifficultySelector>(FindObjectsInactive.Include);

            return _instance;
        }
    }

    public void SelectDifficulty(DifficultyInfo difficultyInfo) {
        _difficultyInfo = difficultyInfo;

        difficultyTitle.text = _difficultyInfo ? _difficultyInfo.title : "";
        difficultyDescription.text = _difficultyInfo ? _difficultyInfo.description : "";
        
        startButton.SetActive(_difficultyInfo);
    }

    public void StartWithThisDifficulty() {
        DifficultyInfo.CurrentDifficulty = _difficultyInfo;
        
        YG_Provider.ShowAndDoAction(LaunchLevel);
    }

    public void UpdateDifficultiesUI() {
        while (difficultiesContent.childCount > 0)
            DestroyImmediate(difficultiesContent.GetChild(0).gameObject);
        
        foreach (var x in difficultyInfos)
            Instantiate(difficultyInfoPrefab, difficultiesContent).SetDifficultyInfo(x);
    }
    
    private void LaunchLevel() => SceneManager.LoadScene($"Level {LevelInfo.CurrentLevelInfo.id}");
}