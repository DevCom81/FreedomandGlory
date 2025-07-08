using UnityEngine;
using UnityEngine.UI;

public class CanonAimUI : MonoBehaviour
{
    [field : SerializeField] public Slider VerticalSlider { get; private set; }
    [field : SerializeField] public Slider HorizontalSlider { get; private set; }
    private TaskCanonComponent _selectedCanonComponent;
    
    public void Initialize(SelectionManager selectionManager, BoatsManager boatsManager)
    {
        VerticalSlider.onValueChanged.AddListener(OnVerticalSliderValueChanged);
        HorizontalSlider.onValueChanged.AddListener(OnHorizontalSliderValueChanged);
        gameObject.SetActive(false);
        selectionManager.Selected += TestOnSelected;
    }

    private void TestOnSelected(SelectableComponent _obj) //TODO : REPLACE
    {
        _selectedCanonComponent = _obj.transform.parent.GetComponent<TaskCanonComponent>();
        gameObject.SetActive(_selectedCanonComponent);
        
        if (!_selectedCanonComponent)
        {
            return;
        }
        
        VerticalSlider.value = _selectedCanonComponent.ShootDirection.x;
        HorizontalSlider.value = _selectedCanonComponent.ShootDirection.y;
    }

    public void OnVerticalSliderValueChanged(float value)
    {
        _selectedCanonComponent?.OnShootDirectionVerticalChanged(value);
    }
    
    private void OnHorizontalSliderValueChanged(float value)
    {
        _selectedCanonComponent?.OnShootDirectionHorizontalChanged(value);
    }
}
