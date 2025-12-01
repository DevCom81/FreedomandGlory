using System.Collections;
using UnityEngine;

public class CameraManager : SystemManager
{
    public Camera Camera;

    [Header("Rotation")]
    [SerializeField] private float minRotationY = -15f;
    [SerializeField] private float maxRotationY = 15f;
    [SerializeField] [Range(0f, 0.5f)] private float Deadzone;

    [Header("Shake")]
    [SerializeField] private bool bShake = false;
    [SerializeField] [Range(0.0f, 5.0f)] private float Length;
    [SerializeField] [Range(0.0f, 3.0f)] private float Intensity;
    [SerializeField] [Range(0.0f, 100.0f)] private float Frequency;

    private float initialY;
    private Vector3 originalPosition;

    private void Awake()
    {
        initialY = Camera.transform.eulerAngles.y;
        originalPosition = Camera.transform.position;
        Debug.Log(originalPosition);
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        float position = Input.mousePosition.x;
        position = Mathf.Clamp(position, 0, Screen.width);
        position = Mathf.InverseLerp(0, Screen.width, position);
        MoveCamera(position);

        if (bShake)
        {
            bShake = false;
            CameraShake(Length, Intensity, Frequency);
        }
    }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);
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

    public void CameraShake(float length, float intensity, float frequency)
    {
        StopAllCoroutines();
        StartCoroutine(Shake(length, intensity, frequency));
    }

    private IEnumerator Shake(float length, float intensity, float frequency)
    {
        float elapsed = 0f;
        float nt = 1.0f / frequency;

        while ( elapsed < length)
        {
            Vector3 Direction = Random.insideUnitCircle;
            Vector3 Origin = Camera.transform.position;
            Vector3 Target = originalPosition + Direction * intensity;
            float timer2 = 0.0f;

            while(timer2 < nt)
            {
                elapsed += Time.deltaTime;
                timer2 += Time.deltaTime;

                float t = Mathf.InverseLerp(0, nt, timer2);
                Camera.transform.position = Vector3.Lerp(Origin, Target, t);
                yield return null;
            }
            Camera.transform.position = Target;
            yield return null;
        }

        Camera.transform.position = originalPosition;
    }
}
