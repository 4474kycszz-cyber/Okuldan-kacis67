using UnityEngine;

namespace DarkSchool
{
    // Lightweight placeholder rig for prototype motion. Replace with licensed skinned humanoid assets for final art.
    public class ProceduralStudentRig : MonoBehaviour
    {
        public Transform leftArm, rightArm, leftLeg, rightLeg, head;
        [SerializeField] private float stride = 28f;
        private SimpleStudentWander wander;
        private float phase;

        private void Awake() { wander = GetComponent<SimpleStudentWander>(); phase = Random.Range(0f, 6.28f); }

        private void Update()
        {
            bool moving = wander && wander.IsMoving;
            phase += Time.deltaTime * (moving ? stride : 2.0f);
            float swing = moving ? Mathf.Sin(phase) * 30f : Mathf.Sin(phase) * 2.5f;
            if (leftArm) leftArm.localRotation = Quaternion.Euler(swing, 0, -5);
            if (rightArm) rightArm.localRotation = Quaternion.Euler(-swing, 0, 5);
            if (leftLeg) leftLeg.localRotation = Quaternion.Euler(-swing * 0.85f, 0, 0);
            if (rightLeg) rightLeg.localRotation = Quaternion.Euler(swing * 0.85f, 0, 0);
            if (head) head.localRotation = Quaternion.Euler(0, Mathf.Sin(phase * 0.35f) * 3f, 0);
        }
    }
}