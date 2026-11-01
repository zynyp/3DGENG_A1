using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ControllerMovement : MonoBehaviour
{
    public DataMovement data;

    public bool DoJump { get; set; }

    [NonSerialized] public Vector3 vel;
    [NonSerialized] public float speedMul;

    [NonSerialized] public Vector3 movement;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        DoJump = false;

        vel = Vector3.zero;
        speedMul = 1.0f;

        movement = Vector3.zero;
    }

    private void Update()
    {
        vel.x = 0.0f;
        vel.z = 0.0f;

        Move();
        Jump();

        controller.Move(vel * Time.deltaTime);
    }

    private void Move()
    {
        vel += data.speedMove * speedMul * movement;
    }

    private void Jump()
    {
        if (controller.isGrounded)
        {
            if (vel.y <= 0.0f) vel.y = -2.0f; // keep the character grounded
            if (DoJump) vel.y = Mathf.Sqrt(data.heightJump * -2.0f * data.yGravity);
        }

        if (DoJump) DoJump = false;

        // if the character hits on the head, remove any upward velocity
        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && vel.y > 0.0f) vel.y = 0.0f;

        vel.y += data.yGravity * Time.deltaTime;
    }
}
