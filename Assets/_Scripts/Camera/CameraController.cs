using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float mouseSen = .5f;
    [SerializeField] private float minYAxis = -35f;
    [SerializeField] private float maxYAxis = 70f;
    [SerializeField] private float xAxis;
    [SerializeField] private float yAxis;

    InputActions inputActions;
    

    private void Awake()
    {
        inputActions = new InputActions();
    }

    private void OnEnable()
    {
        inputActions.Camera.Enable();
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        RotateCamera();
    }

    private void RotateCamera()
    {

        Vector2 mouseDelta = inputActions.Camera.Mouse.ReadValue<Vector2>();

        xAxis += mouseDelta.x * mouseSen;
        yAxis -= mouseDelta.y * mouseSen;

        yAxis = Mathf.Clamp(yAxis, minYAxis, maxYAxis);

        transform.rotation = Quaternion.Euler(yAxis, xAxis, 0f);

    }

}
