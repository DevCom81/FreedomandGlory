using System.Collections.Generic;
using UnityEngine;

namespace ResourcePlacement
{
    public static class BarrelPlacementData
    {
        public static bool saved { get; private set; } = false;
        public static Dictionary<int, BarrelType> placedBarrels { get; private set; } = new();

        public static void PlaceBarrel(int holderId, BarrelType type)
        {
            placedBarrels[holderId] = type;
            saved = true;
        }

        public static void RemoveBarrel(int holderId)
        {
            if (placedBarrels.ContainsKey(holderId))
            {
                placedBarrels.Remove(holderId);
            }
        }

        public static void ClearData()
        {
            placedBarrels.Clear();
            saved = false;
        }
    }
}