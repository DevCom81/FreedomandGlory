using UnityEngine;

public class FreeCamera : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float fastMultiplier = 2f;

    [Header("Mouse Look Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 90f;

    [Header("Toggle Settings")]
    [Tooltip("Touche permettant d'activer/désactiver la freecam.")]
    [SerializeField] private KeyCode toggleKey = KeyCode.Tab;

    private float rotX;
    private float rotY;

    private bool freecamActive = true;

    private void Start()
    {
        EnableFreecam(false);
    }

    private void Update()
    {
        // Toggle freecam
        if (Input.GetKeyDown(toggleKey))
            EnableFreecam(!freecamActive);

        if (freecamActive)
        {
            HandleMouseLook();
            HandleMovement();
        }
    }

    void EnableFreecam(bool enable)
    {
        freecamActive = enable;

        if (enable)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleMouseLook()
    {
        rotX += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotY = Mathf.Clamp(rotY, -maxLookAngle, maxLookAngle);

        transform.rotation = Quaternion.Euler(rotY, rotX, 0f);
    }

    void HandleMovement()
    {
        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift)) speed *= fastMultiplier;

        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) direction += transform.forward;
        if (Input.GetKey(KeyCode.S)) direction -= transform.forward;
        if (Input.GetKey(KeyCode.A)) direction -= transform.right;
        if (Input.GetKey(KeyCode.D)) direction += transform.right;
        if (Input.GetKey(KeyCode.Space)) direction += transform.up;
        if (Input.GetKey(KeyCode.LeftControl)) direction -= transform.up;

        transform.position += direction * speed * Time.deltaTime;
    }
}
