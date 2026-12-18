using System;
using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    private InputActions inputActions;
    public Vector2 MoveDirection { get; private set; }
    public event Action OnJumpPressed;
    public event Action OnDashPressed;

    private void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new InputActions();

            // Đọc giá trị khi di chuyển và reset về (0,0) khi nhả phím
            inputActions.Player.Move.performed += ctx => MoveDirection = ctx.ReadValue<Vector2>();
            inputActions.Player.Move.canceled += ctx => MoveDirection = Vector2.zero;
            
            inputActions.Player.Dash.performed += ctx => OnDashPressed?.Invoke();

            // Khi bấm Jump thì báo cho các script đang lắng nghe (như PlayerMovement)
            inputActions.Player.Jump.performed += ctx => OnJumpPressed?.Invoke();
        }

        inputActions.Enable();
    }

    private void OnDisable()
    {
        // Tắt InputActions khi object bị ẩn/hủy để tránh rò rỉ bộ nhớ
        inputActions?.Disable();
    }
}