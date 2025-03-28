using Boat.Parts;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Boat.Areas
{
    public class BoatAreaManager : MonoBehaviour
    {
        #region Fields

        [SerializeField] private List<DamageZone> damageZones = new List<DamageZone>();
        [SerializeField] private Boat boat;

        #endregion

        #region Properties

        #endregion

        #region Events

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Awake()
        {
            boat = GetComponentInParent<Boat>();
        }
        private void OnValidate()
        {
            boat = GetComponentInParent<Boat>();
            damageZones = GetComponentsInChildren<DamageZone>().ToList();
        }

        #endregion

        #endregion
    }
}
