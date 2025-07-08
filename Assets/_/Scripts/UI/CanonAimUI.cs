using UnityEngine;
using UnityEngine.UI;

public class CanonAimUI : MonoBehaviour
{
    [field : SerializeField] public Slider VerticalSlider { get; private set; }
    [field : SerializeField] public Slider HorizontalSlider { get; private set; }
    
    public void Initialize(SelectionManager selectionManager, BoatsManager boatsManager)
    {
        VerticalSlider.onValueChanged.AddListener(OnVerticalSliderValueChanged);
        HorizontalSlider.onValueChanged.AddListener(OnHorizontalSliderValueChanged);
        gameObject.SetActive(false);
    }

    public void OnVerticalSliderValueChanged(float value)
    {
        Debug.Log($"Vertical Slider Value Changed: {value}");
    }
    
    private void OnHorizontalSliderValueChanged(float value)
    {
        Debug.Log($"Horizontal Slider Value Changed: {value}");
    }
}
