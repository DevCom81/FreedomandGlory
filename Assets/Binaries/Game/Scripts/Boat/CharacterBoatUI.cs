using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.UI
{
    public class CharacterBoatUI : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Boat boat;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat>();
        }

        private void Awake()
        {
            boat = GetComponentInParent<Boat>();
        }

        private void Start()
        {

        }

        #endregion



        #endregion
    }
}
