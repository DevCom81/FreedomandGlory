using UnityEngine;

public class TutorialPumpStepHelper : MonoBehaviour
{
    [SerializeField] private BoatSide side = BoatSide.Player;
    [SerializeField] private float amount = 30f;

    public void AddWaterForPumpStep()
    {
        if (BoatStateManager.Instance != null)
            BoatStateManager.Instance.AddWater(side, amount);
    }
}
