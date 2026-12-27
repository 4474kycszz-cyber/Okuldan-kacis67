using UnityEngine;

public class StudentAmbientMotion : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private float idleSwayDegrees = 1.2f;
    [SerializeField] private float idleSwaySpeed = 1.1f;
    private Quaternion startRotation;
    private float phase;

    private void Awake()
    {
        startRotation = transform.localRotation;
        phase = Random.value * Mathf.PI * 2f;
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        if (animator != null)
        {
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName(idleState))
                animator.CrossFade(idleState, 0.25f);
            return;
        }
        float sway = Mathf.Sin(Time.time * idleSwaySpeed + phase) * idleSwayDegrees;
        transform.localRotation = startRotation * Quaternion.Euler(0f, sway, 0f);
    }
}
