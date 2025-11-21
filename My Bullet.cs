using UnityEngine;

public class MyBullet : MonoBehaviour
{
    [SerializeField] private float damage = 1000f;
    
    public void CheckObjectCollision(Collision collision) {
        // VoiceController.Instance.PlayHit();
        
        if (collision.gameObject.TryGetComponent(out RagdollPart ragdollPart))
            ragdollPart.ApplyDamage(damage);
    }
}