using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchCanvas : MonoBehaviour
{
    [Header("Canvas to Enable/Disable")]
    [SerializeField] private GameObject canvasToEnable;
    [SerializeField] private GameObject canvasToDisable;

    public void Switch()
    {
        if (canvasToEnable != null)
        {
            canvasToEnable.SetActive(true);
        }
        if (canvasToDisable != null)
        {
            canvasToDisable.SetActive(false);
        }
    }
}
