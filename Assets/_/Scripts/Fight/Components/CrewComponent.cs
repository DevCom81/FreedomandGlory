using System;
using UnityEngine;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour, IInputMouseLeftClick
    {
        public event Action<CrewComponent, bool> CrewSelected;
        public event Action<CrewComponent, bool> CrewOvered;
        [field: SerializeField] public Collider Collider { get; private set; }
        [field: SerializeField] public Selected Selected { get; private set; }

        public void OnLeftClick(Vector3 position)
        {
            CrewSelected?.Invoke(this, true);
        }

        void OnMouseEnter()
        {
            CrewOvered?.Invoke(this, true);
        }

        void OnMouseExit()
        {
            CrewOvered?.Invoke(this, false);
        }
    }
}