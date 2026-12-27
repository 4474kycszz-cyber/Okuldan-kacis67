using UnityEngine;

namespace DarkSchool
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMobileController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MobileJoystick moveStick;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Animator animator;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 2.2f;
        [SerializeField] private float runSpeed = 4.2f;
        [SerializeField] private float turnSmoothTime = 0.12f;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private float turnVelocity;
        private bool isRunning;

        public void Configure(MobileJoystick joystick, Transform pivot)
        {
            moveStick = joystick;
            cameraPivot = pivot;
        }

        private void Awake() => controller = GetComponent<CharacterController>();

        private void Update()
        {
            Vector2 input = moveStick ? moveStick.Value : Vector2.zero;
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (keyboard.sqrMagnitude > input.sqrMagnitude) input = Vector2.ClampMagnitude(keyboard, 1f);
            Vector3 forward = cameraPivot ? cameraPivot.forward : transform.forward;
            Vector3 right = cameraPivot ? cameraPivot.right : transform.right;
            forward.y = 0; right.y = 0;
            forward.Normalize(); right.Normalize();

            Vector3 direction = forward * input.y + right * input.x;
            if (direction.sqrMagnitude > 0.01f)
            {
                float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle,
                    ref turnVelocity, turnSmoothTime);
                transform.rotation = Quaternion.Euler(0, angle, 0);
                float currentSpeed = (isRunning || Input.GetKey(KeyCode.LeftShift)) ? runSpeed : walkSpeed;
                controller.Move(direction.normalized * (currentSpeed * Mathf.Clamp01(input.magnitude)) * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);

            if (animator)
            {
                animator.SetFloat("Speed", input.magnitude, 0.12f, Time.deltaTime);
                animator.SetBool("Moving", input.sqrMagnitude > 0.02f);
            }
        }

        public void SetRunning(bool running)
        {
            isRunning = running;
        }
    }
}