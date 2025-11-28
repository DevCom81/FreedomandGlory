using UnityEngine;

namespace Fight
{
    /// <summary>
    /// Composant pour identifier un bateau dans la scène et son affiliation (Player/Enemy).
    /// À attacher aux GameObjects "PlayerShip" et "EnemyShip" dans la scène.
    /// </summary>
    public class ShipComponent : MonoBehaviour
    {
        [Header("Team Affiliation")]
        [Tooltip("Indique si ce bateau appartient au joueur ou à l'ennemi.")]
        [SerializeField] private TeamAffiliation teamAffiliation = TeamAffiliation.Player;

        public TeamAffiliation TeamAffiliation => teamAffiliation;
    }
}

