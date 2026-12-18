
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonCamera : MonoBehaviour
{
    public Transform cameraHolder;

    public float mouseSensitivity = 100f;
    private float xRot;

    public float moveSpeed = 5f;
    private CharacterController controller;

    public float gravity = -9.81f;
    private float verticalVelocity;
    public float jumpHeight = 1.5f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

        // Mouse input
        float mouseX = Mouse.current.delta.x.ReadValue();
        float mouseY = Mouse.current.delta.y.ReadValue();

        // Rotate player
        float yRot = mouseX * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0f, yRot, 0f);

        // Rotate camera
        xRot -= mouseY * mouseSensitivity * Time.deltaTime;
        xRot = Mathf.Clamp(xRot, -90f, 90f);

        cameraHolder.localRotation =
            Quaternion.Euler(xRot, 0f, 0f);

        // Unlock cursor
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Movement input
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current.aKey.isPressed) moveX -= 1f;
        if (Keyboard.current.dKey.isPressed) moveX += 1f;
        if (Keyboard.current.sKey.isPressed) moveY -= 1f;
        if (Keyboard.current.wKey.isPressed) moveY += 1f;

        Vector3 moveDir =
            transform.right * moveX +
            transform.forward * moveY;

        moveDir = moveDir.normalized;

        // Jumping
        if (controller.isGrounded &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Grounding
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Final movement
        Vector3 velocity = moveDir * moveSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
