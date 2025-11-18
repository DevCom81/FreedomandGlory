using System.Collections;
using System.Collections.Generic;
using Fight;
using UnityEngine;
using UnityEngine.UI;

public class SecondResourceUI : MonoBehaviour
{
    [SerializeField] private Image ResourceIcon;

    private void Awake()
    {
        HideUI();
    }

    public void Initialize(Second second)
    {
        second.ResourceSet += SetResourceIcon;
    }

    private void SetResourceIcon(Resource resource)
    {
        if (resource && resource.Icon)
        {
            ShowUI();
            ResourceIcon.sprite = resource.Icon;
        }
        else
        {
            HideUI();
        }
    }

    private void ShowUI()
    {
        gameObject.SetActive(true);
    }

    private void HideUI()
    {
        gameObject.SetActive(false);
    }
}
