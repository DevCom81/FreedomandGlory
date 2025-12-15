using UnityEngine;
using System.Linq;
using Fight;

public class Cannonball : MonoBehaviour
{
    [Tooltip("Cible à atteindre pour déclencher la destruction.")]
    public Transform target;

    [Tooltip("Rayon d'impact autour de la cible.")]
    public float hitRadius = 0.6f;

    [Tooltip("Sécurité: durée max avant autodestruction.")]
    public float maxLifetime = 10f;
    
    [Tooltip("Si true, ce boulet vient du canon du joueur (tire sur l'ennemi)")]
    public bool isPlayerCannonball = true;

    private Vector3 _lastPos;
    private bool _hasHit = false; // Pour éviter de créer plusieurs incidents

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
            if (!_hasHit)
            {
                _hasHit = true;
                CreateIncidentOnPosition(transform.position, isPlayerCannonball ? BoatSide.Enemy : BoatSide.Player);
            }
            Destroy(gameObject);
            return;
        }

        if (SegmentIntersectsSphere(_lastPos, transform.position, target.position, hitRadius))
        {
            if (!_hasHit)
            {
                _hasHit = true;
                CreateIncidentOnPosition(transform.position, isPlayerCannonball ? BoatSide.Enemy : BoatSide.Player);
            }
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
        
        if (_hasHit)
        {
            return; // Éviter de traiter plusieurs collisions
        }
        
        // Ignorer les collisions avec le target (qui est géré par FixedUpdate)
        if (target != null && collision.transform == target)
        {
            Destroy(gameObject);
            return;
        }
        
        // Déterminer le côté touché
        BoatSide targetSide = isPlayerCannonball ? BoatSide.Enemy : BoatSide.Player;
        
        // Créer un incident à la position d'impact
        _hasHit = true;
        CreateIncidentOnPosition(transform.position, targetSide);
        Destroy(gameObject);
    }
    
    private void CreateIncidentOnPosition(Vector3 position, BoatSide targetSide)
    {
        
        // Probabilité de créer un incident (70%)
        float incidentChance = 0.7f;
        float roll = Random.Range(0f, 1f);
        
        if (roll > incidentChance)
        {
            return;
        }
        
        // Choisir aléatoirement entre feu et fuite
        bool createFire = Random.Range(0f, 1f) < 0.5f;
        
        if (createFire)
        {
            // Trouver le FireSpawner correspondant au côté touché
            FireSpawner[] spawners = FindObjectsByType<FireSpawner>(FindObjectsSortMode.None);
            
            foreach (var s in spawners)
            {
                if (s != null)
                {
                }
            }
            
            FireSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
            if (targetSpawner != null)
            {
                targetSpawner.SpawnFireAtPosition(position);
            }
            else
            {
                Debug.LogWarning($"[Cannonball] Aucun FireSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
            }
        }
        else
        {
            // Trouver le LeakSpawner correspondant au côté touché
            LeakSpawner[] spawners = FindObjectsByType<LeakSpawner>(FindObjectsSortMode.None);
            
            foreach (var s in spawners)
            {
                if (s != null)
                {
                }
            }
            
            LeakSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
            if (targetSpawner != null)
            {
                targetSpawner.SpawnLeakAtPosition(position);
            }
            else
            {
                Debug.LogWarning($"[Cannonball] Aucun LeakSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
            }
        }
    }
}
