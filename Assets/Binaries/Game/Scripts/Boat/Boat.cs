using Boat.Equipment;
using Boat.Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat
{
    public class Boat : MonoBehaviour
    {
        [Header("Boat Stats")]
        [SerializeField] private BoatStats stats;

        public BoatStats Stats { get { return stats; } }

    }
}
