using UnityEngine;

public class Mine : MonoBehaviour
{
    [SerializeField] private float damage = 600f;
    
    [Space]
    
    [SerializeField] private GameObject explosion;
    [SerializeField] private float explosionForce = 10000f;
    [SerializeField] private float explosionRadius = 5f;
    
    private TankTracks _tankTracks;

    private void Awake() {
        _tankTracks = FindFirstObjectByType<TankTracks>(FindObjectsInactive.Include);
    }
    
    private void OnTriggerEnter(Collider other) {
        if (other.TryGetComponentInParent(out Tank tank)) Explosion(tank);
    }

    private void Explosion(Tank tank) {
        Vector3 pos = transform.position;
        
        tank.ApplyDamage(damage);
        tank.Explosion(pos, explosionForce * 3f);

        Instantiate(explosion, pos, Quaternion.identity);
        
        _tankTracks.CreateExplosionCrater(pos, explosionRadius, explosionForce);
        
        Destroy(gameObject);
    }
}