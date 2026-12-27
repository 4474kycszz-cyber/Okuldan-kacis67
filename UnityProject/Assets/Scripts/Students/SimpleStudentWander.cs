using UnityEngine;

namespace DarkSchool
{
    public class SimpleStudentWander : MonoBehaviour
    {
        [SerializeField] private float speed = 0.65f;
        [SerializeField] private float pauseMin = 1.2f;
        [SerializeField] private float pauseMax = 3.5f;
        private Vector2 minBounds = new Vector2(-8, -8);
        private Vector2 maxBounds = new Vector2(8, 8);
        private Vector3 target;
        private float pause;
        private float phase;

        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min; maxBounds = max;
            PickTarget();
        }

        public bool IsMoving { get; private set; }\n\n        private void Start() { phase = Random.Range(0f, 6.28f); PickTarget(); }

        private void Update()
        {
            phase += Time.deltaTime * 2f;
            if (pause > 0) { IsMoving = false; pause -= Time.deltaTime; return; }
            Vector3 delta = target - transform.position;
            delta.y = 0;
            if (delta.magnitude < 0.35f) { pause = Random.Range(pauseMin, pauseMax); PickTarget(); return; }
            IsMoving = true;\n            Vector3 direction = delta.normalized;
            transform.position += direction * speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 4f);
            // Small body bob until a rigged walking animation controller is assigned.
            transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Abs(Mathf.Sin(phase * 2f)) * 0.035f, transform.localPosition.z);
        }

        private void PickTarget()
        {
            target = new Vector3(Random.Range(minBounds.x, maxBounds.x), transform.position.y, Random.Range(minBounds.y, maxBounds.y));
        }
    }
}