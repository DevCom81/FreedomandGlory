using UnityEngine;
using UnityEngine.UI;

public class StatBar : MonoBehaviour
{
    public Image fillImage;

    public void SetValue(float value)
    {
        // value entre 0 et 1
        if (fillImage != null)
            fillImage.fillAmount = Mathf.Clamp01(value);
    }

    public void SetColor(Color color)
    {
        if (fillImage != null)
            fillImage.color = color;
    }
}
