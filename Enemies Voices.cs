using UnityEngine;

public class EnemiesVoices : MonoBehaviour
{
    [SerializeField] private float promptDelay = 5f;
    
    [Space]
    
    [SerializeField] private YG_StoryPromptGroup[] dronePrompts;
    [SerializeField] private YG_StoryPromptGroup[] artilleryPrompts;

    private static EnemiesVoices _instance;

    public static EnemiesVoices Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<EnemiesVoices>();

            return _instance;
        }
    }

    private float _delay;

    private void Update() {
        if (_delay > 0f) _delay -= Time.deltaTime;
    }
    
    public void PlayDrone() => PlayPrompt(dronePrompts);
    public void PlayArtillery() => PlayPrompt(artilleryPrompts);

    private void PlayPrompt(YG_StoryPromptGroup[] prompts) {
        if (_delay > 0f) return;

        _delay = promptDelay;
        
        YG_StoryTeller.Instance.PrintPrompt(prompts.Choice());
    }
}