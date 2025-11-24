using System.Collections.Generic;
using UnityEngine;

namespace ResourcePlacement
{
    public static class PlacementData
    {
        public static Dictionary<int, BarrelType> placedBarrels { get; private set; } = new();

        public static void PlaceBarrel(int holderId, BarrelType type)
        {
            placedBarrels[holderId] = type;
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
        }
    }
}