using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FPSPlayer : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float walkSpeed = 4.5f;
    [SerializeField] float runSpeed = 7.0f;
    [SerializeField] float jumpHeight = 1.25f;
    [SerializeField] float gravity = -18f;

    [Header("Cámara")]
    [SerializeField] Transform cameraPivot;
    [SerializeField] float mouseSensitivity = 0.12f;
    [SerializeField] float maxPitch = 80f;

    CharacterController controller;
    float verticalSpeed;
    float pitch;
    float stepTimer;

    public bool InputEnabled { get; set; } = true;
    public float SensitivityMultiplier { get; set; } = 1f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null) Debug.LogError("FPSPlayer: asigne CameraPivot.", this);
    }

    void Start()
    {
        LockCursor();
        AudioManager.EnsureInstance();
    }

    void Update()
    {
        if (!InputEnabled || Keyboard.current == null || Mouse.current == null || cameraPivot == null) return;

        if (Cursor.lockState != CursorLockMode.Locked && Mouse.current.leftButton.wasPressedThisFrame)
            LockCursor();

        Vector2 look = Mouse.current.delta.ReadValue() * (mouseSensitivity * SensitivityMultiplier);
        transform.Rotate(Vector3.up * look.x);
        pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector2 axes = Vector2.zero;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) axes.y += 1;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) axes.y -= 1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) axes.x += 1;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) axes.x -= 1;
        axes = Vector2.ClampMagnitude(axes, 1f);

        bool running = Keyboard.current.leftShiftKey.isPressed;
        float speed = running ? runSpeed : walkSpeed;
        Vector3 horizontal = (transform.right * axes.x + transform.forward * axes.y) * speed;

        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        if (controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalSpeed += gravity * Time.deltaTime;
        controller.Move((horizontal + Vector3.up * verticalSpeed) * Time.deltaTime);

        if (controller.isGrounded && axes.sqrMagnitude > 0.1f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                AudioManager.Instance?.PlayStep();
                stepTimer = running ? 0.32f : 0.48f;
            }
        }
        else
        {
            stepTimer = 0.1f;
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReleaseCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
