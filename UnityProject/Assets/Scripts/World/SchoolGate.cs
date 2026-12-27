using System.Collections;
using UnityEngine;

namespace DarkSchool
{
    public class SchoolGate : MonoBehaviour
    {
        [SerializeField] private Transform leftLeaf;
        [SerializeField] private Transform rightLeaf;
        [SerializeField] private float openAngle = 95f;
        [SerializeField] private float duration = 1.1f;
        [SerializeField] private bool startsOpen;

        private Quaternion leftClosed, rightClosed;
        private bool isOpen;
        private Coroutine motion;

        public Vector3 InteractionPoint => leftLeaf && rightLeaf ? (leftLeaf.position + rightLeaf.position) * 0.5f : transform.position;

        public void Configure(Transform left, Transform right)
        {
            leftLeaf = left;
            rightLeaf = right;
            leftClosed = leftLeaf ? leftLeaf.localRotation : Quaternion.identity;
            rightClosed = rightLeaf ? rightLeaf.localRotation : Quaternion.identity;
            ApplyPose(isOpen ? 1f : 0f);
        }

        private void Awake()
        {
            if (leftLeaf) leftClosed = leftLeaf.localRotation;
            if (rightLeaf) rightClosed = rightLeaf.localRotation;
            isOpen = startsOpen;
            ApplyPose(isOpen ? 1f : 0f);
        }

        public void Toggle()
        {
            isOpen = !isOpen;
            if (motion != null) StopCoroutine(motion);
            motion = StartCoroutine(Animate(isOpen));
        }

        public void Open()
        {
            if (isOpen) return;
            isOpen = true;
            if (motion != null) StopCoroutine(motion);
            motion = StartCoroutine(Animate(true));
        }

        private IEnumerator Animate(bool opening)
        {
            Quaternion leftStart = leftLeaf ? leftLeaf.localRotation : Quaternion.identity;
            Quaternion rightStart = rightLeaf ? rightLeaf.localRotation : Quaternion.identity;
            Quaternion leftEnd = leftClosed * Quaternion.Euler(0, opening ? -openAngle : 0, 0);
            Quaternion rightEnd = rightClosed * Quaternion.Euler(0, opening ? openAngle : 0, 0);
            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime / Mathf.Max(0.05f, duration);
                float eased = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));
                if (leftLeaf) leftLeaf.localRotation = Quaternion.Slerp(leftStart, leftEnd, eased);
                if (rightLeaf) rightLeaf.localRotation = Quaternion.Slerp(rightStart, rightEnd, eased);
                yield return null;
            }
            motion = null;
        }

        private void ApplyPose(float amount)
        {
            if (leftLeaf) leftLeaf.localRotation = leftClosed * Quaternion.Euler(0, -openAngle * amount, 0);
            if (rightLeaf) rightLeaf.localRotation = rightClosed * Quaternion.Euler(0, openAngle * amount, 0);
        }
    }
}