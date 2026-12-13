using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    // find a way to read values of keyboard or joystick 
    // move character based on those values

    private CharacterController characterController;

    [SerializeField] private float horizontalInput;
    [SerializeField] private float verticalInput;
    [SerializeField] private float moveSpeed = 5;
    private float rotateSpeed = 30f;
    private CameraController cameraController;
    InputActions inputActions;
    public Vector2 moveDirection;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        cameraController = GetComponentInChildren<CameraController>();
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
    }

    private void OnEnable()
    {
        if(inputActions == null)
        {
            inputActions = new InputActions();

            inputActions.Player.Move.performed += ctx => moveDirection = ctx.ReadValue<Vector2>();
        }
        inputActions.Enable();
    }

    private void HandleRotation()
    {
        Vector3 cameraForward = cameraController.transform.forward;

        cameraForward.y = 0f;

        if(cameraForward != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }

    }

    private void HandleMovement()
    {

        Vector3 cameraForward = cameraController.transform.forward;
        Vector3 cameraRight = cameraController.transform.right;

        cameraForward.y = 0; cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDir = cameraForward * moveDirection.y + cameraRight * moveDirection.x;
        moveDir.Normalize();

        characterController.Move(moveDir * moveSpeed * Time.deltaTime);

    }



}
