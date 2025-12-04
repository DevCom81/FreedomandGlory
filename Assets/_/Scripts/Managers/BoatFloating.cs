using UnityEngine;

public class BoatBuoyancy : MonoBehaviour
{
    [Header("Wave Settings")]
    public float amplitude = 1f;        // hauteur des vagues
    public float wavelength = 10f;      // longueur d'onde
    public float speed = 2f;            // vitesse de propagation
    public Vector2 direction = new Vector2(1f, 1f); // direction vague

    [Header("Boat")]
    public Transform boat;              // mesh du bateau
    public float heightOffset = 0f;     // ajuste la hauteur si la coque est trop haute/basse
    public float tiltAmount = 5f;       // inclinaison

    float k; // 2pi / wavelength
    float w; // speed * k

    void Start()
    {
        direction.Normalize();
        k = 2 * Mathf.PI / wavelength;
        w = speed * k;
    }

    void Update()
    {
        if (boat == null) return;

        Vector3 pos = boat.position;

        // Dot product 2D entre position et direction
        float dot = pos.x * direction.x + pos.z * direction.y;

        // Hauteur de la vague à cet endroit
        float height = amplitude * Mathf.Sin(k * dot + w * Time.time);

        // Déplacement vertical
        pos.y = height + heightOffset;
        boat.position = pos;

        // Inclinaison du bateau (pitch)
        float pitch = amplitude * k * Mathf.Cos(k * dot + w * Time.time) * tiltAmount;

        boat.rotation = Quaternion.Euler(pitch, boat.eulerAngles.y, 0f);
    }
}
