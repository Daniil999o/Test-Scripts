using UnityEngine;

public class VoiceObject : MonoBehaviour
{
    private enum VoiceType
    {
        Damage,
        TankDamage,
        DamageFriendly,
        DamageCitizen,
        DamageRobot
    }

    [SerializeField] private VoiceType voiceType;

    public void PlayVoice() {
        if (voiceType == VoiceType.Damage)
            VoiceController.Instance.PlayDamage();
        else if (voiceType == VoiceType.TankDamage)
            VoiceController.Instance.PlayTankDamage();
        else if (voiceType == VoiceType.DamageFriendly)
            VoiceController.Instance.PlayDamageFriendly();
        else if (voiceType == VoiceType.DamageCitizen)
            VoiceController.Instance.PlayDamageCitizen();
        else if (voiceType == VoiceType.DamageRobot)
            VoiceController.Instance.PlayDamageRobot();
    }
}