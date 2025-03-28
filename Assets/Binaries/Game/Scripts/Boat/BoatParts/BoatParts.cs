using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Boat.Parts
{
    public class BoatParts : MonoBehaviour
    {
        [SerializeField] private Boat boat;
        [SerializeField] private List<Part> parts = new List<Part>();

        [SerializeField] private List<Mast> masts = new List<Mast>();

        public BoatStats BoatStats { get { return boat.Stats; } }

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat>();    
            parts = GetComponentsInChildren<Part>().ToList();
            masts = GetComponentsInChildren<Mast>().ToList();

            foreach (var part in parts)
            {
                part.SetBoatParts(this);
            }
        }

        private void Awake()
        {
            boat = GetComponentInParent<Boat>();
        }

    }

    public class Part : MonoBehaviour
    {
        protected BoatParts boatParts;

        public BoatParts BoatStats { get { return boatParts; } }

        private void Awake()
        {
            boatParts = GetComponentInParent<BoatParts>();
        }

        public void SetBoatParts(BoatParts _boatParts)
        {
            boatParts = _boatParts;
        }
    }
}
