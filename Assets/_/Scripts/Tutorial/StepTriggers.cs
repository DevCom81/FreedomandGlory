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
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("SelectCrew");
        }
    }

    public void OnCrewMoved()
    {
        Debug.Log("[StepTriggers] OnCrewMoved called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("MoveCrew");
        }
    }

    public void OnPlankPicked()
    {
        Debug.Log("[StepTriggers] OnPlankPicked called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PickupPlank");
        }
    }

    public void OnLeakRepaired()
    {
        Debug.Log("[StepTriggers] OnLeakRepaired called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("RepairLeak");
        }
    }

    public void OnWaterBucketPicked()
    {
        Debug.Log("[StepTriggers] OnWaterBucketPicked called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PickupWater");
        }
    }

    public void OnFireExtinguished()
    {
        Debug.Log("[StepTriggers] OnFireExtinguished called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("ExtinguishFire");
        }
    }

    public void OnCannonballPicked()
    {
        Debug.Log("[StepTriggers] OnCannonballPicked called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PickupCannonball");
        }
    }

    public void OnCannonFired()
    {
        Debug.Log("[StepTriggers] OnCannonFired called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("FireCannon");
        }
    }
}


