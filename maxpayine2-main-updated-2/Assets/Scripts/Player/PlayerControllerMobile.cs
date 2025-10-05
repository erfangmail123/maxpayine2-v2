using UnityEngine;

/// <summary>
/// Simple third-person player controller that reads MobileInput for movement, but also supports keyboard for Editor.
/// - Expects a CharacterController component on the player GameObject.
/// - Uses camera-forward and camera-right to move relative to camera.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerControllerMobile : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpSpeed = 5f;
    private CharacterController controller;
    private Vector3 velocity;
    public Transform cameraTransform;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector2 input = Vector2.zero;
        // Mobile input has priority
        if (MobileInput.Instance != null)
        {
            input = MobileInput.Instance.Movement;
            // consume jump as one-shot
            if (MobileInput.Instance.ConsumeJump())
            {
                Jump();
            }
        }
        // Editor fallback
        if (input == Vector2.zero)
        {
            input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            if (Input.GetButtonDown("Jump")) Jump();
        }

        // movement relative to camera
        Vector3 camForward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 camRight = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
        Vector3 move = (camForward * input.y + camRight * input.x) * moveSpeed;

        controller.Move(move * Time.deltaTime);

        // gravity & simple ground check
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f; // small downward force to keep grounded
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Jump()
    {
        if (controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpSpeed * -2f * gravity);
        }
    }
}
