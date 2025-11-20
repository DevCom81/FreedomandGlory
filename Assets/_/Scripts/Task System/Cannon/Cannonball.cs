using UnityEngine;

public class Cannonball : MonoBehaviour
{
    [Tooltip("Cible à atteindre pour déclencher la destruction.")]
    public Transform target;

    [Tooltip("Rayon d'impact autour de la cible.")]
    public float hitRadius = 0.6f;

    [Tooltip("Sécurité: durée max avant autodestruction.")]
    public float maxLifetime = 10f;

    private Vector3 _lastPos;

    private void OnEnable()
    {
        _lastPos = transform.position;
        if (maxLifetime > 0f) Destroy(gameObject, maxLifetime);
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        if ((transform.position - target.position).sqrMagnitude <= hitRadius * hitRadius)
        {
            Destroy(gameObject);
            return;
        }

        if (SegmentIntersectsSphere(_lastPos, transform.position, target.position, hitRadius))
        {
            Destroy(gameObject);
            return;
        }

        _lastPos = transform.position;
    }

    // Check if the line segment AB intersects with a sphere centered at 'center' with radius 'radius'
    private static bool SegmentIntersectsSphere(Vector3 a, Vector3 b, Vector3 center, float radius)
    {
        Vector3 ab = b - a;
        float abLen2 = ab.sqrMagnitude;
        if (abLen2 < 1e-6f) return (a - center).sqrMagnitude <= radius * radius;
        float t = Vector3.Dot(center - a, ab) / abLen2;
        t = Mathf.Clamp01(t);
        Vector3 closest = a + t * ab;
        return (closest - center).sqrMagnitude <= radius * radius;
    }

    // Handle collision with the target
    private void OnCollisionEnter(Collision collision)
    {
        if (target != null && collision.transform == target)
        {
            Destroy(gameObject);
        }
    }
}
