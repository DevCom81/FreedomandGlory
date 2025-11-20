using UnityEngine;

// Types of resources available
public enum ResourceType
{
    None,
    Cannonball,
    Plank,
    WaterBucket
}

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("Stock bateau")]
    public int boatCannonballs = 10;
    public int boatPlanks = 10;
    public int boatWaterBuckets = 10;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Tries to take a resource of the specified type from the boat's stock
    public bool TryTake(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Cannonball:
                if (boatCannonballs <= 0) return false;
                boatCannonballs--;
                return true;
            case ResourceType.Plank:
                if (boatPlanks <= 0) return false;
                boatPlanks--;
                return true;
            case ResourceType.WaterBucket:
                if (boatWaterBuckets <= 0) return false;
                boatWaterBuckets--;
                return true;
        }
        return false;
    }

    // Returns a resource of the specified type back to the boat's stock
    public void Return(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Cannonball:
                boatCannonballs++;
                break;
            case ResourceType.Plank:
                boatPlanks++;
                break;
            case ResourceType.WaterBucket:
                boatWaterBuckets++;
                break;
        }
    }
}
