using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Transform cameraTransform;

    public float speed = 5f;
    public float mouseSensitivity = 200f;

    private float xRotation = 0f;

    void Start()
    {
        // Fare imlecini gizle ve ekrana kilitle
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Etrafa Bakma (Mouse)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Yukarı/aşağı bakma sınırı

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 2. Yürüme (WASD)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // Basit yerçekimi (sürekli aşağı küçük bir kuvvet)
        move.y = -1f;

        controller.Move(move * speed * Time.deltaTime);
    }
}