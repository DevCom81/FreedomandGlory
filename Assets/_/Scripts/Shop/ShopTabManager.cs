using UnityEngine;

public class ShopTabsManager : MonoBehaviour
{
    public GameObject buyPage;
    public GameObject sellPage;
    public GameObject skillsPage;

    public void ShowBuy()
    {
        buyPage.SetActive(true);
        sellPage.SetActive(false);
        skillsPage.SetActive(false);
    }

    public void ShowSell()
    {
        buyPage.SetActive(false);
        sellPage.SetActive(true);
        skillsPage.SetActive(false);
    }

    public void ShowSkills()
    {
        buyPage.SetActive(false);
        sellPage.SetActive(false);
        skillsPage.SetActive(true);
    }

    void Start()
    {
        ShowBuy();
    }
}