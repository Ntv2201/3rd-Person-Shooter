using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    // find a way to read values of keyboard or joystick 
    // move character based on those values

    private CharacterController characterController;

    [SerializeField] private float horizontalInput;
    [SerializeField] private float verticalInput;
    [SerializeField] private float moveSpeed = 5;
    InputActions inputActions;
    public Vector2 moveDirection;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        HandleMovement();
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

    private void HandleMovement()
    {
        Vector3 move = new Vector3(moveDirection.x, 0, moveDirection.y).normalized;
        characterController.Move(move * moveSpeed * Time.deltaTime);
    }



}
