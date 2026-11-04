using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ControllerMovement : MonoBehaviour
{
    [SerializeField] private float impulseMagMin;

    public DataMovement data;

    public bool DoJump { get; set; }

    [NonSerialized] public Vector3 vel;
    [NonSerialized] public float speedMul;

    [NonSerialized] public Vector3 movement;

    private List<(Vector3, float)> impulsesAndDampings;
    private float velYFromImpulses;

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

        impulsesAndDampings = new();
        velYFromImpulses = 0.0f;
    }

    private void Update()
    {
        vel.x = 0.0f;
        vel.z = 0.0f;

        vel.y -= velYFromImpulses;

        Move();
        Jump();

        controller.Move(vel * Time.deltaTime);
    }

    private void Move()
    {
        vel += data.speedMove * speedMul * movement;

        velYFromImpulses = 0.0f;
        for (int i = 0; i < impulsesAndDampings.Count;)
        {
            var pair = impulsesAndDampings[i];
            var (impulse, damping) = pair;

            if (impulse.magnitude < impulseMagMin)
            {
                impulsesAndDampings.RemoveAt(i);
                continue;
            }

            vel += impulse;
            velYFromImpulses += impulse.y;

            impulsesAndDampings[i] = (impulse * (1.0f - damping * Time.deltaTime), damping);

            i++;
        }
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

    public void ApplyImpulse(Vector3 impulse, float damping)
    {
        impulsesAndDampings.Add((impulse, damping));
    }
}
