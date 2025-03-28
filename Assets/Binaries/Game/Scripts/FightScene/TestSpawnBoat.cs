using Boat;
using CrewManagement;
using UnityEngine;

namespace Test
{
    // Test Spawner for a boat
    public class TestSpawnBoat : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Boat.Boat prefab;
        [SerializeField] private BoatStats stats;
        [SerializeField] private Crew crew;
        [SerializeField] private BotCaptain botCaptain;

        #endregion

        #region Methods

        #region Unity Life Cycle

        void Start()
        {
           Boat.Boat boat= Instantiate(prefab);

            boat.Crew = crew;
            boat.Stats = stats;
            boat.BotCaptain = botCaptain;
        }

        #endregion

        #endregion
    }
}
