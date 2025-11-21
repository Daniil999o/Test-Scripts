using UnityEngine;

public class DataSoundsSetter : MonoBehaviour
{
    [SerializeField] private DataSounds dataSounds;
    
    private void Awake() {
        if (TryGetComponent(out FracturedObject obj)) {
            obj.EventDetachSounds = dataSounds.detachClips;
            obj.EventExplosionSounds = dataSounds.explosionClips;
            obj.EventImpactSounds = dataSounds.impactClips;
            obj.EventDetachedSoundArray = dataSounds.collisionClips;
        } else if (TryGetComponent(out RTC_Fragments fragments)) {
            fragments.brokeClips = dataSounds.detachClips;
            fragments.collisionClips = dataSounds.collisionClips;
        }
    }
}