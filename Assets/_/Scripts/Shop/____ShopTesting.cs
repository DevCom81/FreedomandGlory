using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ____ShopTesting : MonoBehaviour
{
    [SerializeField] private Town town;

    private void Awake()
    {
        GameState.SetCurrentTown(town);
    }
}
