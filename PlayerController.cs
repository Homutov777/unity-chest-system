using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float _speed = 5f;
    public float _gravity = -9.81f;
    public float jumpForce = 5f;
    public CharacterController controller;

    private float verticalVelocity;

    public float mouseSensitivity = 2f;

    public float stanHeight = 2f;
    public float crouchHeight = 2f;
    public float standCameraY = 1.7f;
    public float crouchCameraY = 0.8f;
    private Vector3 originalCenter;
    private float originalHeight;
    
    private bool isMoved = false;

    private Transform cameraTransform;
    private float xRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        cameraTransform = GetComponentInChildren<Camera>().transform;
        Cursor.lockState = CursorLockMode.Locked;

        originalCenter = controller.center;
        originalHeight = controller.height; 
    }

    void Update()
    {
        SeeCamera();

        Walking();

        HandleCrouch();

    }

    void HandleCrouch()
    {

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.LeftControl))
        {
            isMoved = !isMoved;
            if (isMoved)
            {
                controller.height = crouchHeight;
                controller.center = new Vector3(0, crouchHeight / 2, 0);
                cameraTransform.localPosition = new Vector3(0, crouchCameraY, 0);
            }

            else
            {
                controller.height = originalHeight;
                controller.center = originalCenter;
                cameraTransform.localPosition = new Vector3(0, standCameraY, 0);

            }

        }
    }

    void SeeCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

    }

    void Walking()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = (transform.right * horizontal + transform.forward * vertical).normalized;

        Vector3 move = direction * _speed * Time.deltaTime;

        verticalVelocity += _gravity * Time.deltaTime;

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = jumpForce;
        }

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -1f;
        }

        if(transform.position.y < -5f)
        {
            controller.enabled = false;
            transform.position = new Vector3(-77.95f, 5.0903f, 18.655f);
            controller.enabled = true;
            verticalVelocity = 0f;
        }

        if (controller.isGrounded && Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.LeftShift))
        {
            move *= 1.5f;
        }

        move.y = verticalVelocity * Time.deltaTime;

        controller.Move(move);
    }
}