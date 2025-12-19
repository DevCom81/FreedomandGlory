using UnityEngine;

public class CrewPositionSpawn : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public void Spawn(GameObject prefab)
    {
        Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, transform);
    }
}