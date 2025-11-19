using UnityEngine;

public class CameraManager : SystemManager
{
    public Camera Camera;
    [SerializeField] private float minRotationY = -15f;
    [SerializeField] private float maxRotationY = 15f;
    [SerializeField] [Range(0f,0.5f)] private float Deadzone;

    private float initialY;

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);
        initialY = Camera.transform.eulerAngles.y;
    }

    public void MoveCamera(float value)
    {
        if (Camera == null) return;

        float offset = 0f;
        float target = initialY;
        var e = Camera.transform.eulerAngles;

        if (Mathf.Abs(value - 0.5f) <= Deadzone)
        {
            e.y = target;
            Camera.transform.rotation = Quaternion.Euler(e.x, e.y, e.z);
            return;
        }

        if (value < 0.5f - Deadzone)
        {
            float t = Mathf.InverseLerp(0f, 0.5f - Deadzone, value);
            offset = Mathf.Lerp(minRotationY, 0f, t);
        }
        else if (value > 0.5f + Deadzone)
        {
            float t = Mathf.InverseLerp(0.5f + Deadzone, 1f, value);
            offset = Mathf.Lerp(0f, maxRotationY, t);
        }

        float desiredYaw = target + offset;
        desiredYaw = Mathf.Repeat(desiredYaw, 360f);

        Camera.transform.rotation = Quaternion.Euler(e.x, desiredYaw, e.z);
    }
}
