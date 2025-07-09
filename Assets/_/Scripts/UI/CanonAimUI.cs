using Fight;
using UnityEngine;
using UnityEngine.UI;

public class CanonAimUI : MonoBehaviour
{
    [field : SerializeField] public Slider VerticalSlider { get; private set; }
    [field : SerializeField] public Slider HorizontalSlider { get; private set; }
    private TaskCanonComponent _selectedCanonComponent;
    private BoatsManager _boatsManager;
    
    public void Initialize(SelectionManager selectionManager, BoatsManager boatsManager)
    {
        VerticalSlider.onValueChanged.AddListener(OnVerticalSliderValueChanged);
        HorizontalSlider.onValueChanged.AddListener(OnHorizontalSliderValueChanged);
        gameObject.SetActive(false);
        selectionManager.Selected += OnSelected;
        selectionManager.Unselected += OnUnselected;
        _boatsManager = boatsManager;
    }

    private void OnUnselected(SelectableComponent selectableComponent)
    {
        gameObject.SetActive(false);
    }

    private void OnSelected(SelectableComponent selectableComponent) //TODO : REPLACE
    {
        if (!_boatsManager.BoatComponentPlayer.TaskComponents.TryGetValue(selectableComponent, out TaskComponent taskComponent))
        {
            gameObject.SetActive(false);
            return;
        }
        
        _selectedCanonComponent = taskComponent as TaskCanonComponent;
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
