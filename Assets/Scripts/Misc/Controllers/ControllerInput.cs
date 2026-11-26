using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;

using Random = UnityEngine.Random;

[RequireComponent(typeof(ControllerMovement))]
[RequireComponent(typeof(ControllerWeapon))]

[RequireComponent(typeof(CharacterController))]
public class ControllerInput : MonoBehaviour
{
    public enum StateMovement
    {
        Normal,

        Crouch,
        Sprint
    }

    public enum StatePeer
    { 
        None,

        PeerLeft,
        PeerRight
    }

    [SerializeField] private Transform tHand;

    [SerializeField] private float        heightCrouch;
    [SerializeField] private float        heightCrouchCamera;
    [SerializeField] private float           fovCrouch;
    [SerializeField] private float      speedMulCrouch;
    [SerializeField] private float        bobMulCrouch;
    [SerializeField] private float         transCrouch;
    [SerializeField] private float       handMulCrouch;
    [SerializeField] private float opacityWeaponCrouch;

    [SerializeField] private float   speedMulSprint;
    [SerializeField] private float        fovSprint;
    [SerializeField] private float freqBobMulSprint;
    [SerializeField] private float      transSprint;
    [SerializeField] private float     amtMaxSprint;
    [SerializeField] private float     amtUseSprint;
    [SerializeField] private float amtRecoverSprint;

    [SerializeField] private float sensitivityLook;

    [SerializeField] private float   radiusMulMoveShoot;
    [SerializeField] private float radiusMulSprintShoot;

    [SerializeField] private float transSpeedMul;

    [SerializeField] private float           ampBob;
    [SerializeField] private float          freqBob;
    [SerializeField] private float         transBob;
    [SerializeField] private float followHandMulBob;

    [SerializeField] private float distMaxPickup;

    [SerializeField] private float   amtPeer;
    [SerializeField] private float  movePeer;
    [SerializeField] private float transPeer;

    [SerializeField] private float            amtPush;
    [SerializeField] private float thresholdStandPush;

    [SerializeField] private Staminabar staminabar;

    [SerializeField] private HUDHighlight hudHighlight;

    private ControllerMovement controllerMovement;
    private ControllerWeapon   controllerWeapon;

    private CharacterController controller;
    private InputMain input;

    private new Camera camera;

    [NonSerialized] public StateMovement stateMovement;
    [NonSerialized] public StatePeer     statePeer;

    private HashSet<Transform> uninteractablesLooked;

    private Dictionary<Transform, ObjectWeapon> weaponsLooked;
    private Dictionary<Transform, ObjectAmmo> ammoLooked;

    private List<(float, float, float)> cameraOffsetRadiusDurationTimeStart;

    private Vector3 cameraOffset;
    private Vector3 cameraOffsetPrev;

    private float       amtBob;
    private float   amtHandBob;
    private float   freqMulBob;
    private float timeStartBob;

    private float    amtSprint;
    private bool recoverSprint;

    private float      xPeer;
    private float rotatePeer;

    private float xCameraNormal;

    private float heightNormal;
    private float heightNormalCamera;
    private float heightNormalHand;

    private float fovNormal;

    private void Awake()
    {
        controllerMovement = GetComponent<ControllerMovement>();
          controllerWeapon = GetComponent<ControllerWeapon  >();

        controller = GetComponent<CharacterController>();
        input = new(); // must be assigned here since OnEnable() runs before Start()

        camera = GetComponentInChildren<Camera>();
    }

    private void Start()
    {
        stateMovement = StateMovement.Normal;
        statePeer = StatePeer.None;

        uninteractablesLooked = new();
                weaponsLooked = new();
                   ammoLooked = new();

        cameraOffsetRadiusDurationTimeStart = new();

        cameraOffsetPrev = Vector3.zero;
        cameraOffset = cameraOffsetPrev;

            amtSprint = amtMaxSprint;
        recoverSprint = false;

              amtBob = 0.0f;
          amtHandBob = 0.0f;
          freqMulBob = 1.0f;
        timeStartBob = 0.0f;

             xPeer = 0.0f;
        rotatePeer = 0.0f;

        xCameraNormal = camera.transform.localPosition.x;

        heightNormal       = controller.height;
        heightNormalCamera = camera.transform.localPosition.y;
        heightNormalHand   = tHand.localPosition.y;

        fovNormal = camera.fieldOfView;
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

        Jump();
        Crouch();
        Sprint();

        Look();

        Pickup();
        Drop();

        if (Keyboard.current.escapeKey.wasPressedThisFrame) CursorUnlock();
        if (Mouse.current.leftButton.wasPressedThisFrame) CursorLock();
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        if (
            body == null || body.isKinematic ||
            hit.moveDirection.y < thresholdStandPush
        ) return;

        body.AddForceAtPosition(
            new Vector3(
                hit.moveDirection.x,
                0.0f,
                hit.moveDirection.z
            ) * amtPush,

            hit.point,
            ForceMode.Impulse
        );
    }

    private void Move()
    {
        Vector2 inputMove = input.Player.Move.ReadValue<Vector2>();

        Vector3 movement =
            camera.transform.right * inputMove.x +
            camera.transform.forward * inputMove.y;

        movement.y = 0.0f;
        movement.Normalize();

        controllerMovement.movement = movement;

        controllerMovement.speedMul =
            Mathf.Lerp(
                controllerMovement.speedMul,
                stateMovement switch
                {
                    StateMovement.Normal => 1.0f,

                    StateMovement.Crouch => speedMulCrouch,
                    StateMovement.Sprint => recoverSprint ? 1.0f : speedMulSprint,

                    _ => 1.0f
                },

                transSpeedMul * Time.deltaTime
            );

        controllerWeapon.radiusMulShoot =
            stateMovement switch
            {
                StateMovement.Normal => input.Player.Move.IsPressed() ? radiusMulMoveShoot : 1.0f,

                StateMovement.Crouch => 1.0f,
                StateMovement.Sprint => input.Player.Move.IsPressed() && !recoverSprint ? radiusMulSprintShoot : 1.0f,

                _ => 1.0f
            };

        if (input.Player.Move.WasPressedThisFrame()) timeStartBob = Time.time;

        amtBob = input.Player.Move.IsPressed() && controller.isGrounded ? Mathf.Sin((Time.time - timeStartBob) * freqBob * freqMulBob) * ampBob : Mathf.Lerp(amtBob, 0.0f, transBob * Time.deltaTime);
        amtHandBob = amtBob * followHandMulBob;
    }

    private void Jump()
    {
        if (input.Player.Jump.IsPressed()) controllerMovement.DoJump = true;
    }

    private void Crouch()
    {
        if (input.Player.Crouch.WasPressedThisFrame())
        {
            stateMovement = stateMovement == StateMovement.Crouch ? StateMovement.Normal : StateMovement.Crouch;

            if (stateMovement == StateMovement.Crouch) controllerWeapon.MakeSeeThrough();
            else controllerWeapon.MakeOpaque();
        }

        bool isCrouching = stateMovement == StateMovement.Crouch;

        float heightPrev = controller.height;
        controller.height = isCrouching ? heightCrouch : heightNormal;

        float heightDiff = (controller.height - heightPrev) / 2.0f;

        if (Mathf.Abs(heightDiff) > 0.01f) controller.Move(heightDiff * Vector3.up);

        xPeer =
            Mathf.Lerp(
                xPeer,

                statePeer switch
                {
                    StatePeer.None => 0.0f,

                    StatePeer.PeerLeft  => -movePeer,
                    StatePeer.PeerRight =>  movePeer,

                    _ => 0.0f
                },

                transPeer * Time.deltaTime
            ) + xCameraNormal;

        camera.transform.localPosition -= cameraOffsetPrev;

        cameraOffset = Vector3.zero;
        for (int i = 0; i < cameraOffsetRadiusDurationTimeStart.Count;)
        {
            var (radius, durationSecs, timeStartSecs) = cameraOffsetRadiusDurationTimeStart[i];

            if (Time.time - timeStartSecs > durationSecs)
            {
                cameraOffsetRadiusDurationTimeStart.RemoveAt(i);
                continue;
            }

            cameraOffset += (Vector3)Random.insideUnitCircle * radius;

            i++;
        }

        camera.transform.localPosition =
            camera.transform.localPosition
                .WithX(xPeer)
                .WithY(Mathf.Lerp(camera.transform.localPosition.y - heightDiff, isCrouching ? heightCrouchCamera + amtBob * bobMulCrouch : heightNormalCamera + amtBob, transCrouch * Time.deltaTime)) + cameraOffset;
        
        cameraOffsetPrev = cameraOffset;

        tHand.localPosition = tHand.localPosition.WithY(Mathf.Lerp(tHand.localPosition.y - heightDiff, isCrouching ? heightNormalHand * followHandMulBob + amtHandBob * bobMulCrouch : heightNormalHand + amtHandBob, transCrouch * Time.deltaTime));
    }

    private void Sprint()
    {
        if (input.Player.Sprint.WasPressedThisFrame())
        {
            stateMovement = stateMovement == StateMovement.Sprint ? StateMovement.Normal : StateMovement.Sprint;
            if (stateMovement == StateMovement.Sprint) recoverSprint = false;

            controllerWeapon.MakeOpaque();
        }

        bool isSprinting = stateMovement == StateMovement.Sprint;

        staminabar.amtStamina    =    amtSprint;   
        staminabar.amtStaminaMax = amtMaxSprint;

        if (isSprinting && !recoverSprint && input.Player.Move.IsPressed()) amtSprint -= amtUseSprint * Time.deltaTime;
        else amtSprint = Mathf.Min(amtSprint + amtRecoverSprint * Time.deltaTime, amtMaxSprint);

        if (amtSprint <= 0.0f) recoverSprint = true;

        freqMulBob = isSprinting && !recoverSprint ? freqBobMulSprint : 1.0f;
        camera.fieldOfView =
            Mathf.LerpAngle(
                camera.fieldOfView,

                stateMovement switch
                {
                    StateMovement.Normal => fovNormal,

                    StateMovement.Sprint => recoverSprint ? fovNormal : fovSprint,
                    StateMovement.Crouch => controllerWeapon.IsHoldingWeapon ? fovCrouch : fovNormal,

                    _ => fovNormal
                },
                
                transSprint * Time.deltaTime
            );
    }

    private void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;
        
        Vector2 inputLook = input.Player.Look.ReadValue<Vector2>();

        float yaw = inputLook.x * sensitivityLook;
        transform.Rotate(yaw * Vector3.up, Space.Self);

        float pitch = -inputLook.y * sensitivityLook;

        float pitchCurr = camera.transform.localEulerAngles.x;
        if (pitchCurr > 180.0f) pitchCurr -= 360.0f;

        if (input.Player.PeerLeft .WasPressedThisFrame()) statePeer = statePeer == StatePeer.PeerLeft  ? StatePeer.None : StatePeer.PeerLeft ;
        if (input.Player.PeerRight.WasPressedThisFrame()) statePeer = statePeer == StatePeer.PeerRight ? StatePeer.None : StatePeer.PeerRight;

        rotatePeer =
            Mathf.Lerp(
                rotatePeer, 

                statePeer switch
                {
                    StatePeer.None => 0.0f,

                    StatePeer.PeerLeft  =>  amtPeer,
                    StatePeer.PeerRight => -amtPeer,

                    _ => 0.0f
                },

                transPeer * Time.deltaTime
            );

        camera.transform.localRotation = Quaternion.Euler(
            Mathf.Clamp(
                pitchCurr + pitch,

                // epsilons (0.001f) to fix direction vectors for camera.transform when looking at 90 deg angles
                -90.0f + 0.001f,
                 90.0f - 0.001f
            ),

            0.0f,
            rotatePeer
        );
    }

    private void Pickup()
    {
        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, distMaxPickup))
        {
            Transform transform = hit.transform;
            if (uninteractablesLooked.Contains(transform))
            {
                hudHighlight.Hide();
                return;
            }

            if (weaponsLooked.TryGetValue(transform, out var w) || transform.TryGetComponent<ObjectWeapon>(out w))
            {
                if (!weaponsLooked.ContainsKey(transform)) weaponsLooked.Add(transform, w);

                w.opacitySeeThrough = opacityWeaponCrouch;

                hudHighlight.Show();
                hudHighlight.SetTextPickup(w.data.name);

                if (input.Player.Pickup.WasPressedThisFrame()) controllerWeapon.Pickup(w);

                return;
            }

            if (ammoLooked.TryGetValue(transform, out var a) || transform.TryGetComponent<ObjectAmmo>(out a))
            {
                if (!ammoLooked.ContainsKey(transform)) ammoLooked.Add(transform, a);

                if (!controllerWeapon.IsHoldingWeapon)
                {
                    hudHighlight.Hide();
                    return;
                }

                hudHighlight.Show();
                hudHighlight.SetTextPickup(transform.gameObject);

                if (input.Player.Pickup.WasPressedThisFrame())
                {
                    controllerWeapon.PickupAmmo();
                    Destroy(transform.gameObject);
                }

                return;
            }

            uninteractablesLooked.Add(transform);

            hudHighlight.Hide();
        }
        else hudHighlight.Hide();
    }

    private void Drop()
    {
        if (input.Player.Drop.WasPressedThisFrame()) controllerWeapon.Drop();
    }

    public void AddCameraOffset(float radius, float durationSecs)
    {
        cameraOffsetRadiusDurationTimeStart.Add((radius, durationSecs, Time.time));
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
