using System;
using UnityEngine;

namespace ResourcePlacement
{
    public class PlacementPlacer : MonoBehaviour
    {
        [SerializeField] private PlacementLocation[] placementLocations;

        private void Start()
        {
            if (PlacementData.saved)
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
                if (holder.defaultType != BarrelType.None)
                {
                    GameObject barrel = PlacementUtils.GetBarrelOfType(holder.defaultType);
                    if (barrel != null)
                    {
                        barrel.transform.position = holder.transform.position;
                        barrel.transform.rotation = holder.transform.rotation;
                    }
                }
            }
        }

        private void PlaceSavedBarrels()
        {
            foreach (var holder in placementLocations)
            {
                PlacementData.placedBarrels.TryGetValue(holder.id, out BarrelType placedType);
                if (placedType != BarrelType.None)
                {
                    GameObject barrel = PlacementUtils.GetBarrelOfType(placedType);
                    if (barrel != null)
                    {
                        barrel.transform.position = holder.transform.position;
                        barrel.transform.rotation = holder.transform.rotation;
                    }
                }
            }
        }
    }
}

