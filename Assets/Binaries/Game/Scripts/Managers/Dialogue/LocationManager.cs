using System;
using System.Collections;
using System.Collections.Generic;
using Locations;
using Dialogue;
using UnityEngine;

namespace Managers
{
    public enum ELocationId
    {
        SOMEWHERE,
        MAIN_ISLAND,
        TAVERN,
        PORT,
        MARKET,
        PALOS_HUB,
        PALOS_DOCKS,
        PALOS_TAVERN,
        PALOS_SHOP,
        PALOS_BACKSTREET
    }
    [Serializable]
    public class LocationManagerData
    {
        #region Fields
        [SerializeField] public SerializableDictionary<ELocationId, bool> locationsLockState;
        [SerializeField] public bool marketFullyOpen;

        #endregion
    }
    public class LocationManager : Manager<LocationManager>
    {
        #region Fields
        [SerializeField] public LocationManagerData data;
        [SerializeField] public float fadeDuration = 1f;
        public Location currentLocation = null;
        #endregion

        #region Methods
        public void SetLocationLockState(ELocationId _locationId, bool _lockState)
        {
            data.locationsLockState[_locationId] = _lockState;
        }
        public bool IsLocationLocked(ELocationId _locationId)
        {
            return data.locationsLockState[_locationId];
        }
        public void RefreshCurrentLocation()
        {
            if (currentLocation != null)
                currentLocation.OpenLocation();
        }
        #endregion
    }
}
