using UnityEngine;

[RequireComponent(typeof(Animator))]
public class OpticsAnimator : MonoBehaviour
{
    [SerializeField] private bool inOptic;
    
    private void OnEnable() {
        Set(inOptic);
    }

    public void SetSilent(bool value) => inOptic = value;

    private void Set(bool value) {
        inOptic = value;

        if (TryGetComponent(out Animator animator)) {
            animator.SetBool("In", inOptic);
            animator.SetTrigger(inOptic ? "InIdle" : "OutIdle");
        }
    }
}