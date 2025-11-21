using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class CutsceneLoader : MonoBehaviour
{
    [SerializeField] private string cutsceneName = "КАТСЦЕНА";
    [SerializeField] private LevelInfo levelInfo;
    [SerializeField] private TMP_Text cutsceneNameInfo;
    [SerializeField] private TMP_Text cutsceneSalaryInfo;
    
    [Space]
    
    [SerializeField] private GameObject[] hiddenHud;
    [SerializeField] private GameObject hideCameras;
    [SerializeField] private RTC_TankController tankController;
    [SerializeField] private GameObject cutsceneHud;

    [Space]

    [SerializeField] private GameObject cutsceneCamera;
    
    [Space]
    
    [SerializeField] private float cutsceneLength = 15f;

    [Space]

    [SerializeField] private AudioSource sceneNameSource;
    [SerializeField] private AudioClip sceneNameClip;

    public LevelInfo LevelInfo => levelInfo;

    private IEnumerator _startCutsceneCoroutine;
    private IEnumerator _cursorUnlockerCoroutine;
    
    private bool _isCutscene;
    
    private void Start() {
        _isCutscene = true;
        
        _startCutsceneCoroutine = IE_StartCutscene();
        _cursorUnlockerCoroutine = IE_CursorUnlocker();
        
        StartCoroutine(_startCutsceneCoroutine);
        StartCoroutine(_cursorUnlockerCoroutine);
    }

    public void StopCutscene() {
        EndCutscene();
    }

    private IEnumerator IE_CursorUnlocker() {
        while (enabled && _isCutscene) {
            if (YG_GameMenu.LockCursor) YG_GameMenu.LockCursor = false;

            yield return null;
        }
    }

    private IEnumerator IE_StartCutscene() {
        string text =
            $"Эпизод {(levelInfo ? levelInfo.id : SceneManager.GetActiveScene().name.Split(' ')[1])}\n«{(levelInfo ? levelInfo.title : cutsceneName)}»";
        cutsceneNameInfo.text = $"{text}";
        cutsceneSalaryInfo.text = $"{levelInfo.salary} <sprite name=coin>";
        sceneNameSource.clip = sceneNameClip;
        sceneNameSource.Play();
        
        yield return null;
        
        cutsceneHud.SetActive(true);
        foreach (var x in hiddenHud) x.SetActive(false);
        hideCameras.SetActive(false);
        tankController.canControl = false;

        yield return new WaitForSeconds(cutsceneLength);
        
        EndCutscene();
    }

    private void EndCutscene() {
        _isCutscene = false;
        
        StopCoroutine(_startCutsceneCoroutine);
        StopCoroutine(_cursorUnlockerCoroutine);
        
        YG_GameMenu.LockCursor = true;
        
        cutsceneHud.SetActive(false);
        foreach (var x in hiddenHud) x.SetActive(true);
        hideCameras.SetActive(true);
        tankController.canControl = true;
        
        sceneNameSource.Stop();
        
        Destroy(cutsceneCamera);
    }
}