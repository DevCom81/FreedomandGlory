using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.Areas
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private bool isAvailable = true;

        public bool IsAvailable { get { return isAvailable; } set { isAvailable = value; } } 
    }
}
