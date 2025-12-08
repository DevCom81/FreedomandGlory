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
            Debug.Log($"[Cannonball] FixedUpdate: Distance au target <= hitRadius, destruction du boulet. Position: {transform.position}, Target: {target.position}, _hasHit: {_hasHit}");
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
            Debug.Log($"[Cannonball] FixedUpdate: Segment intersecte la sphère du target, destruction du boulet. Position: {transform.position}, _hasHit: {_hasHit}");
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
        Debug.Log($"[Cannonball] OnCollisionEnter appelé ! Collision avec: {collision.collider.name}, _hasHit: {_hasHit}");
        
        if (_hasHit)
        {
            Debug.Log("[Cannonball] Déjà touché, ignoré.");
            return; // Éviter de traiter plusieurs collisions
        }
        
        // Ignorer les collisions avec le target (qui est géré par FixedUpdate)
        if (target != null && collision.transform == target)
        {
            Debug.Log("[Cannonball] Collision avec le target, destruction du boulet.");
            Destroy(gameObject);
            return;
        }
        
        // Déterminer le côté touché
        BoatSide targetSide = isPlayerCannonball ? BoatSide.Enemy : BoatSide.Player;
        Debug.Log($"[Cannonball] Côté touché: {targetSide} (isPlayerCannonball: {isPlayerCannonball})");
        
        // Créer un incident à la position d'impact
        _hasHit = true;
        Debug.Log($"[Cannonball] Appel de CreateIncidentOnPosition à la position {transform.position}");
        CreateIncidentOnPosition(transform.position, targetSide);
        Destroy(gameObject);
    }
    
    private void CreateIncidentOnPosition(Vector3 position, BoatSide targetSide)
    {
        Debug.Log($"[Cannonball] CreateIncidentOnPosition appelé. Position: {position}, Côté: {targetSide}");
        
        // Probabilité de créer un incident (70%)
        float incidentChance = 0.7f;
        float roll = Random.Range(0f, 1f);
        Debug.Log($"[Cannonball] Roll pour probabilité: {roll} (seuil: {incidentChance})");
        
        if (roll > incidentChance)
        {
            Debug.Log($"[Cannonball] Pas d'incident cette fois (probabilité: {incidentChance}, roll: {roll})");
            return;
        }
        
        // Choisir aléatoirement entre feu et fuite
        bool createFire = Random.Range(0f, 1f) < 0.5f;
        Debug.Log($"[Cannonball] Type d'incident choisi: {(createFire ? "Feu" : "Fuite")}");
        
        if (createFire)
        {
            // Trouver le FireSpawner correspondant au côté touché
            FireSpawner[] spawners = FindObjectsByType<FireSpawner>(FindObjectsSortMode.None);
            Debug.Log($"[Cannonball] FireSpawners trouvés: {spawners.Length}");
            
            foreach (var s in spawners)
            {
                if (s != null)
                {
                    Debug.Log($"[Cannonball] FireSpawner trouvé: Side={s.Side}, TargetSide={targetSide}");
                }
            }
            
            FireSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
            if (targetSpawner != null)
            {
                Debug.Log($"[Cannonball] Création d'un feu sur {targetSide} à la position {position}");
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
            Debug.Log($"[Cannonball] LeakSpawners trouvés: {spawners.Length}");
            
            foreach (var s in spawners)
            {
                if (s != null)
                {
                    Debug.Log($"[Cannonball] LeakSpawner trouvé: Side={s.Side}, TargetSide={targetSide}");
                }
            }
            
            LeakSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
            if (targetSpawner != null)
            {
                Debug.Log($"[Cannonball] Création d'une fuite sur {targetSide} à la position {position}");
                targetSpawner.SpawnLeakAtPosition(position);
            }
            else
            {
                Debug.LogWarning($"[Cannonball] Aucun LeakSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
            }
        }
    }
}
