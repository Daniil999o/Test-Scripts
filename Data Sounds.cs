using UnityEngine;

[CreateAssetMenu]
public class DataSounds : ScriptableObject
{
    [SerializeField] private string name;

    [Space]

    public AudioClip[] detachClips;
    public AudioClip[] explosionClips;
    public AudioClip[] impactClips;
    public AudioClip[] collisionClips;
}