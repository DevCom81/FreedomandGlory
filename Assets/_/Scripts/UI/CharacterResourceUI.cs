using System.Collections;
using System.Collections.Generic;
using Fight;
using UnityEngine;
using UnityEngine.UI;

public class CharacterResourceUI : MonoBehaviour
{
    [SerializeField] private Image ResourceIcon;

    private void Awake()
    {
        HideUI();
    }

    public void Initialize(CharacterInventory character)
    {
        character.OnResourceChanged += resource => SetResourceIcon(ResourceUtils.GetResource(resource));
    }

    // Sets the resource icon based on the provided resource
    private void SetResourceIcon(Resource resource)
    {
        Debug.Log("Setting resource icon: " + (resource != null ? resource.Type.ToString() : "None"));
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
