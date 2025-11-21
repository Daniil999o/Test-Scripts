using UnityEngine;

public class LevelShows : MonoBehaviour
{
    [SerializeField] private LevelInfo[] levels;
    [SerializeField] private Transform levelsContent;
    [SerializeField] private LevelInfoUI levelInfoUIPrefab;

    public void Start() {
        UpdateLevels();
    }

    public void UpdateLevels() {
        while (levelsContent.childCount > 0) DestroyImmediate(levelsContent.GetChild(0).gameObject);
        
        foreach (var x in levels)
            Instantiate(levelInfoUIPrefab, levelsContent).SetLevelInfo(x);
    }
}