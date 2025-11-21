using UnityEngine;

public class ExplosionCheckOut : MonoBehaviour
{
    [SerializeField] private float distanceToHide = 30f;

    private Transform _transform;
    private Animator _animator;

    private Health _health;

    private void Awake() {
        _health = GetComponent<Health>();
        _transform = GetComponent<Transform>();
        _animator = GetComponentInChildren<Animator>();
    }

    public static void CheckOut(Vector3 explosionPos) {
        foreach (var x in FindObjectsByType<ExplosionCheckOut>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            x._CheckOut(explosionPos);
    }

    private void _CheckOut(Vector3 explosionPos) {
        if (_health.Died) return;
        
        if (Vector3.Distance(_transform.position, explosionPos) < distanceToHide)
            Hide();
    }

    private void Hide() {
        _animator.SetBool("Hide", true);
        
        VoiceController.Instance.PlayIncoming();
        
        Invoke(nameof(UnHide), Random.Range(3f, 6f));
    }

    private void UnHide() {
        _animator.SetBool("Hide", false);
    }
}