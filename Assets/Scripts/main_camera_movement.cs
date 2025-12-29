using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class main_camera_movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    
    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // Lock and hide cursor
        //Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // WASD movement
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        
        Vector3 movement = (transform.right * moveX + transform.forward * moveZ) * moveSpeed * Time.deltaTime;
        transform.position += movement;

        // Mouse rotation
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            rotationY += mouseX;
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            transform.eulerAngles = new Vector3(rotationX, rotationY, 0f);
        }

        // Unlock cursor with ESC
        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    Cursor.lockState = CursorLockMode.None;
        //}
    }
}