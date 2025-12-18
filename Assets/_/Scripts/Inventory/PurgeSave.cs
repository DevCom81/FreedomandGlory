using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PurgeSave : MonoBehaviour
{
    public void ClearSave()
    {
        InventoryManager.Instance?.ClearSave();

        var rm = ResourceManager.Instance;
        if (rm != null)
        {
            rm.ClearSave();
        }
        else
        {
            ResourceManager.DeletePlayerSaveFile();
        }
    }
}
