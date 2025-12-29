using UnityEngine;

public class CrewPositionSpawn : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public void Spawn(GameObject prefab)
    {
        if (prefab == null || spawnPoint == null) return;

        Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, transform);
    }
}