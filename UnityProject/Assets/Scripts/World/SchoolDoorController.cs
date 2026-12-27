using System.Collections;
using UnityEngine;

namespace DarkSchool
{
    public class SchoolDoorController : MonoBehaviour
    {
        [SerializeField] private Transform leftLeaf;
        [SerializeField] private Transform rightLeaf;
        [SerializeField] private float openAngle = 92f;
        [SerializeField] private float duration = 0.9f;
        private Quaternion leftClosed, rightClosed;
        private bool opened;
        private Coroutine routine;

        public void Configure(Transform left, Transform right)
        {
            leftLeaf = left; rightLeaf = right;
            leftClosed = left ? left.localRotation : Quaternion.identity;
            rightClosed = right ? right.localRotation : Quaternion.identity;
        }

        public void Open()
        {
            if (opened) return;
            opened = true;
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            Quaternion leftStart = leftLeaf ? leftLeaf.localRotation : Quaternion.identity;
            Quaternion rightStart = rightLeaf ? rightLeaf.localRotation : Quaternion.identity;
            Quaternion leftEnd = leftClosed * Quaternion.Euler(0, -openAngle, 0);
            Quaternion rightEnd = rightClosed * Quaternion.Euler(0, openAngle, 0);
            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime / Mathf.Max(0.05f, duration);
                float eased = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));
                if (leftLeaf) leftLeaf.localRotation = Quaternion.Slerp(leftStart, leftEnd, eased);
                if (rightLeaf) rightLeaf.localRotation = Quaternion.Slerp(rightStart, rightEnd, eased);
                yield return null;
            }
            routine = null;
        }
    }
}