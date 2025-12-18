using UnityEngine;

public class CrewPositionSpawn : MonoBehaviour
{
    private Transform spawnPoint;

    public void Spawn(GameObject prefab)
    {
        Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, transform);
    }
}