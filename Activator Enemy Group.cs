using UnityEngine;

public class ActivatorEnemyGroup : MonoBehaviour
{
    [SerializeField] private bool active;
    
    public bool Active {
        get => active;
        set {
            active = value;
            
            foreach (var x in GetComponentsInChildren<Artillery>(true))
                x.ActiveSet(active);
            foreach (var x in GetComponentsInChildren<ActiveEnemyVehicle>(true))
                x.Active = value;
            foreach (var x in GetComponentsInChildren<QuadCopter>(true)) {
                if (value)
                    x.StartFollowingSilent(0f);
            }
            foreach (var x in GetComponentsInChildren<QuadCopterKamikaze>(true)) {
                if (value)
                    x.StartFollowingSilent(0f);
            }
        }
    }

    private void Start() {
        Active = active;
    }
}