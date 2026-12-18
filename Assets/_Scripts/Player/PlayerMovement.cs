using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputManager))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotateSpeed = 30f;

    [Header("Dash Setting")]
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashTime = .2f;
    [SerializeField] private float dashCooldown = 1f;
    private bool canDash = true;
    private bool isDashing = false;

    [Header("Jump & Gravity Settings")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float verticalVelocity;
    private bool isJumping = false;

    private CameraController cameraController;
    private CharacterController characterController;
    private PlayerInputManager inputManager;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        inputManager = GetComponent<PlayerInputManager>();
        cameraController = GetComponentInChildren<CameraController>();
    }

    private void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện nhảy từ PlayerInputManager
        if (inputManager != null)
        {
            inputManager.OnJumpPressed += HandleJump;
            inputManager.OnDashPressed += HandleDash;
        }
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi script bị tắt để tránh lỗi
        if (inputManager != null)
        {
            inputManager.OnJumpPressed -= HandleJump;
            inputManager.OnDashPressed -= HandleDash;
        }
    }

    private void Update()
    {
        if(isDashing) return;

        HandleMovement();
        HandleGravity();
        HandleRotation();
    }

    private void HandleRotation()
    {
        if (cameraController == null) return;

        Vector3 cameraForward = cameraController.transform.forward;
        cameraForward.y = 0f;

        if (cameraForward != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }

    private Vector3 GetMoveDirection()
    {
        if (cameraController == null) return Vector3.zero;

        Vector2 moveInput = inputManager.MoveDirection;

        Vector3 cameraForward = cameraController.transform.forward;
        Vector3 cameraRight = cameraController.transform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = cameraForward * moveInput.y + cameraRight * moveInput.x;

        return moveDirection.normalized;
    }

    private void HandleMovement()
    {
        Vector3 moveDir = GetMoveDirection();
        Vector3 finalVelocity = (moveDir * moveSpeed) + (Vector3.up * verticalVelocity);
        characterController.Move(finalVelocity * Time.deltaTime);
    }

    private void HandleGravity()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
            isJumping = false;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    private void HandleJump()
    {
        if (characterController.isGrounded && !isDashing)
        {
            verticalVelocity = jumpForce;
            isJumping = true;
        }
    }

    private void HandleDash()
    {
        if(!canDash || isDashing) return;

        StartCoroutine(DashRoutine());

    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        canDash = false;

        Vector3 dashDirection = GetMoveDirection();

        if(dashDirection == Vector3.zero)
        {
            dashDirection = transform.forward;
        }

        float startTime = Time.time;
        while(Time.time < startTime + dashTime)
        {
            characterController.Move(dashDirection * dashSpeed * Time.deltaTime);
            yield return null; // Wait till the next frame
        }
        
        isDashing = false;
        verticalVelocity = 0;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}