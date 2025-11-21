using UnityEngine;

public class ActiveEnemyVehicle : MonoBehaviour
{
    [SerializeField] private bool active;
    
    public bool Active {
        get => active;
        set {
            active = value;

            if (TryGetComponent(out YG_Vehicle vehicle)) vehicle.MovingForward = active;
            
            foreach (var x in GetComponentsInChildren<Artillery>(true))
                x.ActiveSet(active);
        }
    }

    private void Start() {
        Active = active;
    }
}