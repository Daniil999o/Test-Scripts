using UnityEngine;

public class TankDie : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        if (other.TryGetComponentInParent(out Tank tank))
            tank.ApplyDamage(1000000);
        else if (other.TryGetComponentInParent(out EnemyWaterDie enemyWaterDie))
            enemyWaterDie.Die();
    }
}