using System.Diagnostics;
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
        UnityEngine.Debug.Log("[StepTriggers] OnCrewSelected called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("SelectCrew");
        }
    }

    public void OnCrewMoved()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnCrewMoved called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("MoveCrew");
        }
    }

    public void OnPlankPicked()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnPlankPicked called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PickupPlank");
        }
    }

    public void OnLeakRepaired()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnLeakRepaired called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("RepairLeak");
        }
    }

    public void OnPumpUsed()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnPumpUsed called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PumpWater");
        }
    }

    public void OnWaterBucketPicked()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnWaterBucketPicked called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PickupWater");
        }
    }

    public void OnFireExtinguished()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnFireExtinguished called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("ExtinguishFire");
        }
    }

    public void OnCannonballPicked()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnCannonballPicked called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("PickupCannonball");
        }
    }

    public void OnCannonFired()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnCannonFired called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("FireCannon");
        }
    }

    public void OnRudderManned()
    {
        UnityEngine.Debug.Log("[StepTriggers] OnRudderManned called");
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null)
        {
            tutorialManager.TryValidateStep("UseRudder");
        }
    }

}