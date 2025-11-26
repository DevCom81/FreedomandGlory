using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrelSlotData : MonoBehaviour
{
    [field : SerializeField] public int id { get; private set; }
    [field : SerializeField] public BarrelType defaultType { get; private set; }

    private void Start()
    {
        HideGraphics();
    }

    private void HideGraphics()
    {
        var graphics = GetComponentsInChildren<Renderer>();
        foreach (var graphic in graphics)
        {
            graphic.enabled = false;
        }
    }
}
