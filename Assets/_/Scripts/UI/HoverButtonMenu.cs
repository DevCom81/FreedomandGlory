using UnityEngine;
using UnityEngine.EventSystems;

public class HoverButtonMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Éléments à activer lors du hover")]
    [SerializeField] private GameObject icon;
    [SerializeField] private GameObject background;

    private void Start()
    {
        if (icon != null) icon.SetActive(false);
        if (background != null) background.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (icon != null) icon.SetActive(true);
        if (background != null) background.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (icon != null) icon.SetActive(false);
        if (background != null) background.SetActive(false);
    }
}
