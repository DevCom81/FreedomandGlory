using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopTextUI : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private void Awake()
    {
        if (!text)
            Debug.LogError("Text component is not assigned in the inspector.", this);
    }

    public void SetText(string newText)
    {
        if (text)
        {
            text.text = newText;
        }
        else
        {
            Debug.LogError("Text component is not assigned.", this);
        }
    }

    public void ClearText()
    {
        if (text)
        {
            text.text = string.Empty;
        }
        else
        {
            Debug.LogError("Text component is not assigned.", this);
        }
    }
}
