using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_movements : MonoBehaviour
{
    public Transform cameraTransform;

    private Rigidbody rb;

    private Vector2 direction;
    public float velocity = 5f;


    public float JumpForce = 5f;
    public bool CanJump = true;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Move (InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && CanJump)
        {
            rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            CanJump=false;
        }
    }

    private void FixedUpdate()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right; 

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement = right * direction.x + forward * direction.y;
        rb.MovePosition(rb.position + movement * velocity * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            CanJump = true;
        }
    }
}
 
