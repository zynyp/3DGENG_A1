using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class InputController : MonoBehaviour
{
    [SerializeField] private float speedMove;

    [SerializeField] private float heightJump;

    [SerializeField] private float heightCrouch;
    [SerializeField] private float heightCrouchCamera;
    [SerializeField] private float transCrouch;

    [SerializeField] private float sensitivityLook;

    [SerializeField] private float yGravity;

    private CharacterController controller;
    private InputMain input;

    private new Camera camera;

    private Vector3 vel;

    private float heightNormal;
    private float heightNormalCamera;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = new(); // must be assigned here since OnEnable() runs before Start()

        camera = GetComponentInChildren<Camera>();
    }

    private void Start()
    {
        vel = Vector3.zero;

        heightNormal = controller.height;
        heightNormalCamera = camera.transform.localPosition.y;

        camera.transform.localRotation = Quaternion.Euler(Vector3.zero); // fix issue where the camera will start facing in the extreme up direction.
    }

    private void OnEnable()
    {
        input.Enable();
        CursorLock();
    }

    private void OnDisable()
    {
        input.Disable();
        CursorUnlock();
    }

    private void Update()
    {
        vel.x = 0.0f;
        vel.z = 0.0f;

        Move();

        Jump();
        Crouch();
        Sprint();

        controller.Move(vel * Time.deltaTime);

        Look();

        if (Keyboard.current.escapeKey.wasPressedThisFrame) CursorUnlock();
        if (Mouse.current.leftButton.wasPressedThisFrame) CursorLock();
    }

    private void Move()
    {
        Vector2 inputMove = input.Player.Move.ReadValue<Vector2>();

        Vector3 movement =
            camera.transform.right   * inputMove.x +
            camera.transform.forward * inputMove.y;

        movement.y = 0.0f;
        movement.Normalize();

        vel += speedMove * movement;
    }

    private void Jump()
    {
        if (controller.isGrounded)
        {
            if (vel.y <= 0.0f) vel.y = -2.0f; // keep the character grounded
            if (input.Player.Jump.IsPressed()) vel.y = Mathf.Sqrt(heightJump * -2.0f * yGravity);
        }

        vel.y += yGravity * Time.deltaTime;
    }

    private void Crouch()
    {
        bool isCrouching = input.Player.Crouch.IsPressed();

        float heightPrev = controller.height;
        controller.height = isCrouching ? heightCrouch : heightNormal;

        float heightDiff = (controller.height - heightPrev) / 2.0f;

        controller.Move(heightDiff * Vector3.up);

        camera.transform.localPosition = camera.transform.localPosition.WithY(camera.transform.localPosition.y - heightDiff);
        camera.transform.localPosition = camera.transform.localPosition.WithY(Mathf.Lerp(camera.transform.localPosition.y, isCrouching ? heightCrouchCamera : heightNormalCamera, transCrouch * Time.deltaTime));
    }

    private void Sprint()
    {

    }

    private void Look()
    {
        Vector2 inputLook = input.Player.Look.ReadValue<Vector2>();

        float yaw = inputLook.x * sensitivityLook;
        transform.Rotate(yaw * Vector3.up, Space.Self);

        float pitch = -inputLook.y * sensitivityLook;

        float pitchCurr = camera.transform.localEulerAngles.x;
        if (pitchCurr > 180.0f) pitchCurr -= 360.0f;

        camera.transform.localRotation = Quaternion.Euler(
            Mathf.Clamp(
                pitchCurr + pitch,

                // epsilons (0.001f) to fix direction vectors for camera.transform when looking at 90 deg angles
                -90.0f + 0.001f,
                 90.0f - 0.001f
            ),

            0.0f,
            0.0f
        );
    }

    private void CursorLock()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void CursorUnlock()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
