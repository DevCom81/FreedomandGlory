using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PurgeSaveTreasure : MonoBehaviour
{
    public void ClearSave()
    {
        InventoryManager.Instance.ClearSave();
    }
}
