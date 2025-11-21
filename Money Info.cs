using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class MoneyInfo : MonoBehaviour
{
    [SerializeField] private string prefix;
    [SerializeField] private string postfix;
    
    private TMP_Text _text;

    private TMP_Text Text {
        get {
            if (!_text) _text = GetComponent<TMP_Text>();

            return _text;
        }
    }

    private void OnEnable() {
        UpdateInfo();
    }
    
    private void UpdateInfo() => Text.text = $"{prefix}{PlayerStat.Money}{postfix}";

    public static void UpdateInfos() {
        foreach (var x in FindObjectsByType<MoneyInfo>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            x.UpdateInfo();
    }
}