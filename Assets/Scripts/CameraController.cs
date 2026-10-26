using UnityEngine;
using UnityEngine.InputSystem;
public class CameraController : MonoBehaviour
{
    [SerializeField] float mouseSensitivity = 0.1f;
    Transform playerBody;

    float xRotation = 0f;


    void Start()
    {
      Cursor.lockState = CursorLockMode.Locked;
      playerBody = transform.parent;
    }

    void CameraRotation()
    {
        float mouseX = Mouse.current.delta.ReadValue().x * mouseSensitivity;
        float mouseY = Mouse.current.delta.ReadValue().y * mouseSensitivity;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    // Update is called once per frame
    void Update()
    {
        CameraRotation();
    }
}
