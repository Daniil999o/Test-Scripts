using UnityEngine;

public class TankUpgrades : MonoBehaviour
{
    private void Awake() {
        UpdateUpgrades();
    }

    private void UpdateUpgrades() {
        RTC_TankController controller = GetComponent<RTC_TankController>();
        Health health = GetComponent<Health>();
        RTC_TankGunController gun = GetComponent<RTC_TankGunController>();

        foreach (var x in Shop.UnlockedItems) {
            controller.engineTorque += x.torqueBonus;
            controller.maxSpeed += x.maxSpeedBonus;
            controller.steerInput += x.steerBonus;
            controller.brakeTorque += x.brakeBonus;
            health.AddToMaxHealth(x.hpBonus);
            gun.rotationTorque = (int)(gun.rotationTorque + x.gunRotationBonus);
        }

        DifficultyInfo currentDifficulty = DifficultyInfo.CurrentDifficulty;
        
        health.MultiplyHealth(currentDifficulty.hpModifier);
    }
}