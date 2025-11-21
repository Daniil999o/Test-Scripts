using UnityEngine;
using UnityEngine.Events;
using YG;

public class MainMenu : MonoBehaviour
{
    private static MainMenu _instance;

    public static MainMenu Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);

            return _instance;
        }
    }

    [SerializeField] private UnityEvent difficultyEvent;

    private void Start() {
        PlayerStat.SetKills(0);
    }

    public void InvokeDifficulty() {
        difficultyEvent?.Invoke();
    }

    public void ResetProgress() {
        PlayerStat.UserLevel = 1;
    }
}