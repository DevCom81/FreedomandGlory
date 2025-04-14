using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using TMPro;
using UnityEngine;

namespace InventoryManagement
{
    [CreateAssetMenu(fileName = "UsableItemData", menuName = "Inventory/UsableItemData", order = 0)]
    public class UsableItemData : ItemData
    {
        #region Champs
        public ESecondStat eSecondStat;
        public int value;
        #endregion
    }
}