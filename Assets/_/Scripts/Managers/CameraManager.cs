using UnityEngine;

public class CameraManager : SystemManager
{
    public Camera Camera;
    [SerializeField] private float minRotationY = -15f;
    [SerializeField] private float maxRotationY = 15f;

    private float initialY;

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);
        initialY = Camera.transform.eulerAngles.y;
    }

    public void MoveCamera(float value)
    {
        float offset = Mathf.Lerp(minRotationY, maxRotationY, Mathf.Clamp01(value));
        float target = initialY + offset;

        var e = Camera.transform.eulerAngles;
        e.y = target;
        Camera.transform.eulerAngles = e;
    }
}
