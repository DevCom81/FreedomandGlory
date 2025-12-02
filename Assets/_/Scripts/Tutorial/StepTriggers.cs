using UnityEngine;

public class StepTriggers : MonoBehaviour
{
    public static StepTriggers Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnCrewSelected()
    {
        Debug.Log("[StepTriggers] OnCrewSelected called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("SelectCrew");
        }
    }

    public void OnCrewMoved()
    {
        Debug.Log("[StepTriggers] OnCrewMoved called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("MoveCrew");
        }
    }

    public void OnPlankPicked()
    {
        Debug.Log("[StepTriggers] OnPlankPicked called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("PickupPlank");
        }
    }

    public void OnLeakRepaired()
    {
        Debug.Log("[StepTriggers] OnLeakRepaired called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("RepairLeak");
        }
    }

    public void OnWaterBucketPicked()
    {
        Debug.Log("[StepTriggers] OnWaterBucketPicked called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("PickupWater");
        }
    }

    public void OnFireExtinguished()
    {
        Debug.Log("[StepTriggers] OnFireExtinguished called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("ExtinguishFire");
        }
    }

    public void OnCannonballPicked()
    {
        Debug.Log("[StepTriggers] OnCannonballPicked called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("PickupCannonball");
        }
    }

    public void OnCannonFired()
    {
        Debug.Log("[StepTriggers] OnCannonFired called");
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.TryValidateStep("FireCannon");
        }
    }
}


