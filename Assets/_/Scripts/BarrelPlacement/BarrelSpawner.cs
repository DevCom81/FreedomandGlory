using System;
using UnityEngine;

namespace ResourcePlacement
{
    public class BarrelSpawner : MonoBehaviour
    {
        [SerializeField] private BarrelSlotData[] placementLocations;

        private void Start()
        {
            if (BarrelPlacementData.saved)
            {
                PlaceSavedBarrels();
            }
            else
            {
                PlaceDefaultBarrels();
            }
        }

        private void PlaceDefaultBarrels()
        {
            foreach (var holder in placementLocations)
            {
                SpawnBarrel(holder, holder.defaultType);
            }
        }

        private void PlaceSavedBarrels()
        {
            foreach (var holder in placementLocations)
            {
                BarrelPlacementData.placedBarrels.TryGetValue(holder.id, out BarrelType placedType);
                SpawnBarrel(holder, placedType);
            }
        }

        private static void SpawnBarrel(BarrelSlotData holder, BarrelType placedType)
        {
            if (placedType != BarrelType.None)
            {
                GameObject barrel = BarrelPlacementUtils.GetBarrelOfType(placedType);
                if (barrel != null)
                {
                    barrel.transform.position = holder.transform.position;
                    barrel.transform.rotation = holder.transform.rotation;
                    barrel.transform.SetParent(holder.transform);
                }
            }
        }
    }
}

