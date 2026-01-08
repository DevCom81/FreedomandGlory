using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ____ShopTesting : MonoBehaviour
{
    [SerializeField] private Town town;

    [SerializeField] private InventoryItem[] testItem;

    private void Awake()
    {
        GameState.SetCurrentTown(town);

        foreach (var item in testItem)
        {
            InventoryManager.Instance.PlayerInventory.Add(item.id, item.quantity);
        }
    }
}
