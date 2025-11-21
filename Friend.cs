using UnityEngine;

public class Friend : MonoBehaviour
{
    private bool _die;
    public bool Die {
        get => _die;
        set {
            if (!_die && value)
                FindFirstObjectByType<GameInfo>(FindObjectsInactive.Include).CustomEndLevel("СОЮЗНЫЕ ВОЙСКА ПОСТРАДАЛИ");
            _die = value;
        }
    }
}