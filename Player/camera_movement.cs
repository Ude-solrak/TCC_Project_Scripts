using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
public class camera_movement : MonoBehaviour
{

    public Transform playerbody;

    public float sensibility_mouse = 7f;
    public float sensibility_controller = 70f;

    private float xRotation = 0f;

    private Vector2 lookInput;


      private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

   public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    void Update()
    {

        bool isController = Gamepad.current != null && Gamepad.current.rightStick.IsActuated();

        float sens = isController ? sensibility_controller : sensibility_mouse;
        
        float mouseX = lookInput.x * sens * Time.deltaTime;
        float mouseY = lookInput.y * sens * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90);

        transform.localRotation = Quaternion.Euler(xRotation, 0f , 0f);
        playerbody.Rotate(Vector3.up * mouseX); 
    }
}
