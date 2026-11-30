using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    InputSystem_Actions inputs;
    Rigidbody rb;

    public float Speed = 5;
    public float sensibilityX = 0.5f;
    public float jumpForce = 5f;

    Vector3 movimiento;

    private void Awake()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();

        rb = GetComponent<Rigidbody>();
        rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {

    }

    void Update()
    {
        transform.localEulerAngles += new Vector3(
            0,
            Mouse.current.delta.ReadValue().x * sensibilityX,
            0
        );

        Vector3 dir = inputs.Player.Move.ReadValue<Vector2>();
        dir.z = dir.y;
        dir.y = 0;

        movimiento = Vector3.zero;

        if (dir.z < 0)
            movimiento += transform.forward * dir.z * Speed;
        else
            movimiento += transform.forward * dir.z * Speed;

        movimiento += transform.right * dir.x *Speed;

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(
            movimiento.x,
            rb.linearVelocity.y,
            movimiento.z
        );
    }
}
