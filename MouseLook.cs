using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 0.1f;
    public Transform playerBody;

    private float xRotation = 0f;
    private InputAction lookAction;

    void Awake()
    {
        lookAction = new InputAction(
            "Look",
            InputActionType.Value,
            "<Mouse>/delta"
        );
    }

    void OnEnable()
    {
        lookAction.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        lookAction.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        Vector2 mouseDelta = lookAction.ReadValue<Vector2>() * sensitivity;

        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseDelta.x);
    }
}