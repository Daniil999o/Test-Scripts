using UnityEngine;

public class EnemyWaterDie : MonoBehaviour
{
    private Friend _friend;
    private EnemyFragments _enemyFragments;

    private void Awake() {
        _friend = GetComponent<Friend>();
        _enemyFragments = GetComponent<EnemyFragments>();
    }
    
    public void Die() {
        if (_friend)
            _friend.Die = true;
        if (_enemyFragments)
            _enemyFragments.Die = true;
        
        if (TryGetComponent(out YG_Vehicle vehicle))
            Destroy(vehicle);
    }
}