using UnityEngine;

public class ConvoiChecker : MonoBehaviour
{
    [field: SerializeField] public bool StartConvoi { get; set; }
    [field: SerializeField] public bool ConvoiInZone { get; set; }
    
    [Space]
    
    [SerializeField] private string myObjectName;

    private bool CheckName(string objName) => objName.ToLower() == myObjectName.ToLower();

    public void EnableConvoi(TriggerTarget target) {
        if (!CheckName(target.Name)) return;

        ConvoiInZone = true;
    }
    
    public void EndConvoi(TriggerTarget target) {
        if (!CheckName(target.Name)) return;

        FindFirstObjectByType<GameInfo>(FindObjectsInactive.Include).CustomEndLevel("КОНВОЙ ПРОЕХАЛ ЧЕРЕЗ МОСТ");
    }
    
    public void EndConvoiOfficer(TriggerTarget target) {
        if (!CheckName(target.Name)) return;

        FindFirstObjectByType<GameInfo>(FindObjectsInactive.Include).CustomEndLevel("ВРАЖЕСКИЙ ОФИЦЕР СБЕЖАЛ");
    }

    public void CheckConvoi() {
        if (!StartConvoi || ConvoiInZone) return;
        
        FindFirstObjectByType<GameInfo>(FindObjectsInactive.Include).CustomEndLevel("ВЫ СПУГНУЛИ КОНВОЙ");
    }
}