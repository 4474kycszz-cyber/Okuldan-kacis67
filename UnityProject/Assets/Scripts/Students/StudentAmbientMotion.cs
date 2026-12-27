using UnityEngine;

namespace DarkSchool
{
    [RequireComponent(typeof(Animator))]
    public class StudentAmbientMotion : MonoBehaviour
    {
        [SerializeField] private float idleSway = 0.025f;
        [SerializeField] private float pace = 0.7f;
        [SerializeField] private bool useRandomStart = true;

        private Animator animator;
        private Vector3 basePosition;
        private float phase;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            basePosition = transform.localPosition;
            phase = useRandomStart ? Random.Range(0f, 6.28f) : 0f;
        }

        private void Update()
        {
            phase += Time.deltaTime * pace;
            transform.localPosition = basePosition + Vector3.up * (Mathf.Sin(phase) * idleSway);
            if (animator) animator.SetFloat("IdleOffset", Mathf.Sin(phase) * 0.15f);
        }
    }
}