using System;
using Fight;
using UnityEngine;

namespace BattleShip
{
    public class CrewComponent : MonoBehaviour
    {
        [HideInInspector] public Second Second;
        [field: SerializeField] public Collider Collider { get; private set; }
    }
}