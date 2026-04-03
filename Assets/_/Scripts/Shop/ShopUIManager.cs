using UnityEngine;
using System.Collections;

public class ShopUIManager : MonoBehaviour
{
    public GameObject shopPanel;
    public GameObject openShopButton;
    public VendorUI vendorUI;
    public DialogueUI dialogueUI;

    public void OpenShop()
    {
        shopPanel.SetActive(true);
        openShopButton.SetActive(false); // cache le bouton

        StartCoroutine(OpenSequence());
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        openShopButton.SetActive(true);
    }

    IEnumerator OpenSequence()
    {
        yield return new WaitForSeconds(0.3f);
        vendorUI.ShowVendor();

        yield return new WaitForSeconds(0.3f);
        dialogueUI.ShowDialogue("Bienvenue à vous, désirez vous commercer ?");
    }
}