using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.Collections.Generic;
using CrewManagement;
using Unity.AI.Navigation;
using UnityEngine.AI;
using UI;
using Boat.Areas;
using Attributes;
using System.Linq;
using Boat.UI;
using MyNameSpace;


namespace StateMachine
{
    public class CharactersSpawner : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Boat.Boat boat;
        [SerializeField] private List<Spawner> spawners = new List<Spawner>();
        [SerializeField] private CharacterBoatUI characterBoatUI;

        [SerializeField] Crew crew;
        [SerializeField] private OverlayFollowObject followPlayer;

        //PRIVATES
        GameObject prefabCharacter;
        Second crewMemberScriptable;
        int crewMemberCount;

        #endregion

        #region Propreties

        public Crew Crew { get => crew; set => crew = value; }
        public Second CrewMemberScriptable { get => crewMemberScriptable; set =>crewMemberScriptable = value; }

        #endregion

        #region Methods

        #region Unity LifeCycle

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat.Boat>();

        }

        private void Awake()
        {
            boat = GetComponentInParent<Boat.Boat>();
            characterBoatUI = boat.CharacterBoatUI;
        }
        void Start()
        {
            Crew = boat.Crew;
            crewMemberCount = crew.EmployedSeconds.Count;
            PickUpSpawners();
            SpawnCharacters();
        }

        #endregion


        [Button("Pick Up Spawners")]
        public void PickUpSpawners()
        {
            spawners = GetComponentsInChildren<Spawner>().ToList();
        }

        [Button("Clear Spawners")]
        public void ClearSpawners()
        {
            spawners.Clear();
        }

        public Spawner GetAvailableSpawner()
        {
            foreach (Spawner spawner in spawners)
            {
                if (spawner.IsAvailable) return spawner;
            }
            return null;
        }


        private void SpawnCharacters()
        {
            // lecture de la liste Crew.CrewMembers
            for (int i = 0; i < crewMemberCount; i++)
            {

                crewMemberScriptable = crew.EmployedSeconds[i];
                prefabCharacter = crewMemberScriptable.PrefabCharacter;

                Spawner spawner = GetAvailableSpawner();
                GameObject instantiate_character;

                if (spawner == null)
                {
                    instantiate_character = Instantiate(prefabCharacter, transform.position, Quaternion.identity);
                }
                else
                {
                    instantiate_character = Instantiate(prefabCharacter, spawner.transform.position, Quaternion.identity);
                }
                    OverlayFollowObject instance_player_follow = Instantiate(followPlayer, characterBoatUI.transform);

                    instance_player_follow.FollowObject(instantiate_character.transform);

                    CrewMemberComponent crewMemberComponent = instantiate_character.GetComponentInChildren<CrewMemberComponent>();


                    // Ajouter le composant ScriptableObject au GameObject "Graphics"
                    if (crewMemberScriptable != null && crewMemberComponent != null)
                    {
                        crewMemberComponent.SetupCrewMember(crewMemberScriptable);
                        crewMemberComponent.playerLogo = instance_player_follow.GetComponent<PlayerLogo>();
                    }
                    else
                    {
                        Debug.LogError($"ScriptableObject for crew member {i} is null.");
                    }
                
            }
        }

        #endregion
    }
}