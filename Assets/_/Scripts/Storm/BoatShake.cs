using UnityEngine;

public class BoatShake : MonoBehaviour
{
    public float amplitude = 0.2f;
    public float frequency = 1.5f;

    void Update()
    {
        float y = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.localEulerAngles = new Vector3(y * 2f, 0, y);
    }
}
