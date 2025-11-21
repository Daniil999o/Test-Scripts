using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyInfoUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleInfo;
    [SerializeField] private TMP_Text descriptionInfo;
    [SerializeField] private Image avatarInfo;

    private DifficultyInfo _difficultyInfo;
    
    public void SelectDifficulty() => YG_Provider.ShowAndDoAction(_SelectDifficulty);
    private void _SelectDifficulty() => DifficultySelector.Instance.SelectDifficulty(_difficultyInfo);
    
    public void SetDifficultyInfo(DifficultyInfo difficultyInfo) {
        _difficultyInfo = difficultyInfo;

        titleInfo.text = _difficultyInfo.title;
        descriptionInfo.text = _difficultyInfo.shortDescription;
        avatarInfo.sprite = _difficultyInfo.avatar;
    }
}