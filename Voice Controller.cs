using UnityEngine;
using System.Collections;

public class VoiceController : MonoBehaviour
{
    [SerializeField] private AudioSource voiceSource;

    [Space]

    [SerializeField] private AudioClip[] reloadClips;
    [SerializeField] private AudioClip[] hitClips;

    [Space]

    [SerializeField] private AudioClip[] damageClips;
    [SerializeField] private AudioClip[] damageFriendlyClips;
    [SerializeField] private AudioClip[] tankDamageClips;
    [SerializeField] private AudioClip[] citizenDamageClips;
    [SerializeField] private AudioClip[] robotDamageClips;
    [SerializeField] private AudioClip[] incomingClips;

    private static VoiceController _instance;

    public static VoiceController Instance {
        get {
            if (!_instance) _instance = FindFirstObjectByType<VoiceController>();

            return _instance;
        }
    }

    public void PlayReload() => StartCoroutine(IE_PlayReload());

    public void PlayHit() => PlayClip(hitClips);

    public void PlayDamage() => PlayClip(damageClips);
    
    public void PlayDamageFriendly() => PlayClip(damageFriendlyClips);
    
    public void PlayTankDamage() => PlayClip(tankDamageClips);
    
    public void PlayDamageCitizen() => PlayClip(citizenDamageClips);
    public void PlayDamageRobot() => PlayClip(robotDamageClips);

    public void PlayIncoming() => PlayClip(incomingClips);

    public void PlayClip(AudioClip[] clips) => PlayClip(clips.Choice());
    
    public void PlayClip(AudioClip clip) => voiceSource.PlayOneShot(clip);

    private IEnumerator IE_PlayReload() {
        yield return new WaitForSeconds(2f);
        
        PlayClip(reloadClips);
    }
}