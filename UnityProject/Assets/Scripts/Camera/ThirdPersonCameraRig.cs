using UnityEngine;

namespace DarkSchool
{
    public class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.55f, 1.55f, 0f);
        [SerializeField] private float distance = 3.6f;
        [SerializeField] private float sensitivity = 0.14f;
        [SerializeField] private float followSharpness = 14f;
        [SerializeField] private float pitch = 8f;
        private float yaw;

        public void Configure(Transform followTarget, float initialYaw = 0f)
        {
            target = followTarget;
            yaw = initialYaw;
        }

        public void AddLookInput(Vector2 delta)
        {
            yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -18f, 38f);
        }

        private void LateUpdate()
        {
            if (!target) return;
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + shoulderOffset;
            Vector3 desired = focus - rotation * Vector3.forward * distance;
            if (Physics.Linecast(focus, desired, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
                desired = hit.point + hit.normal * 0.12f;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        }
    }
}