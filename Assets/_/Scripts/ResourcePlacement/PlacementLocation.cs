using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementLocation : MonoBehaviour
{
    [field : SerializeField] public int id { get; private set; }
    [field : SerializeField] public BarrelType defaultType { get; private set; }

    private void Start()
    {
        gameObject.SetActive(false);
    }
}
