using UnityEngine;

public class CrewPositionSpawn : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public GameObject Spawn(GameObject prefab, bool isDuplicate = false)
    {
        if (prefab == null || spawnPoint == null) return null;

        return Instantiate(prefab, spawnPoint.position + (isDuplicate ? Vector3.right : Vector3.zero), spawnPoint.rotation, transform);
    }
}