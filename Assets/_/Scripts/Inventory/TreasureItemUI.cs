using UnityEngine;
using UnityEngine.UI;

public class TreasureItemUI : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Image icon;

    public void Init(SO_Treasure treasure)
    {
        background.color = Color.white;
        icon.sprite = null;

        if (treasure.icon != null)
        {
            icon.gameObject.SetActive(true);
            icon.sprite = treasure.icon;
        }
        else
        {
            icon.gameObject.SetActive(false);
            background.color = treasure.fallbackColor;
        }
    }

}