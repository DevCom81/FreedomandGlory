using System;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class IncidentSpawnPoint
    {
        [field: SerializeField] public Transform Point { get; private set; }
        public IncidentComponent CurrentIncidentComponent;
        
        public bool IsOccupied => CurrentIncidentComponent != null;
    }
}