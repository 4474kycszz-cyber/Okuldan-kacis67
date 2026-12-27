using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMobileController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private MobileJoystick movementJoystick;
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2.4f;
    [SerializeField] private float runSpeed = 4.8f;
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private float gravity = -20f;
    [Header("Camera")]
    [SerializeField] private float lookSensitivity = 0.12f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 55f;

    private CharacterController controller;
    private Vector2 lookInput;
    private float pitch = 12f;
    private float verticalVelocity;
    private bool running;

    private void Awake() { controller = GetComponent<CharacterController>(); }
    public void SetLookInput(Vector2 delta) { lookInput = delta; }
    public void SetRunning(bool value) { running = value; }

    private void LateUpdate()
    {
        if (cameraPivot == null) return;
        pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        transform.Rotate(Vector3.up, lookInput.x * lookSensitivity, Space.World);
        lookInput = Vector2.zero;
    }

    private void Update()
    {
        Vector2 input = movementJoystick != null ? movementJoystick.Value : Vector2.zero;
        Vector3 move = transform.forward * input.y + transform.right * input.x;
        move = Vector3.ClampMagnitude(move, 1f);
        float speed = running ? runSpeed : walkSpeed;
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }
    }
}
