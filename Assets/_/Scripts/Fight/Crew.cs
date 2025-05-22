using System;
using UnityEngine;


namespace BattleShip
{
    public class Crew : MonoBehaviour, IInputMouseLeftClick
    {
        public event Action<Crew> CrewSelected;
        [field: SerializeField] public Collider Collider { get; private set; }

        public void OnLeftClick(Vector3 position)
        {
            CrewSelected?.Invoke(this);
        }
    }
}