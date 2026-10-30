using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class InputController : MonoBehaviour
{
    [SerializeField] private float speedMove;
    [SerializeField] private float sensitivityLook;

    private CharacterController controller;
    private InputMain input;

    private new Camera camera;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = new();

        camera = GetComponentInChildren<Camera>();
    }

    private void Start()
    {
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
        Move();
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

        controller.Move(speedMove * Time.deltaTime * movement);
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
