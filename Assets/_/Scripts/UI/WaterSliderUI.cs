using UnityEngine;
using UnityEngine.UI;
using Fight;

public class WaterSliderUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private BoatSide side = BoatSide.Player;

    [Tooltip("Higher = faster catch up")]
    [SerializeField] private float smoothSpeed = 10f;

    private float displayValue;

    private void Awake()
    {
        if (!slider) slider = GetComponent<Slider>();
    }

    private void Start()
    {
        if (BoatStateManager.Instance == null) return;

        var boat = BoatStateManager.Instance.GetBoat(side);
        displayValue = boat.waterAmount;

        slider.maxValue = boat.maxWater;
    }

    private void Update()
    {
        if (BoatStateManager.Instance == null) return;

        var boat = BoatStateManager.Instance.GetBoat(side);
        float real = boat.waterAmount;

        displayValue = Mathf.Lerp(displayValue, real, Time.deltaTime * smoothSpeed);

        if (Mathf.Abs(displayValue - real) < 0.01f)
            displayValue = real;

        slider.value = displayValue;
    }
}
