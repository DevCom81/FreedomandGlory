using UnityEngine;

public class PortLocationHover : MonoBehaviour
{
    private void OnMouseEnter()
    {
        // Exemple : changer curseur / jouer un son
        Debug.Log("Hover enter");
    }

    private void OnMouseExit()
    {
        Debug.Log("Hover exit");
    }
}
