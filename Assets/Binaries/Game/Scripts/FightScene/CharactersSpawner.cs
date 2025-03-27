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


namespace StateMachine
{
    public class CharactersSpawner : MonoBehaviour
    {
        #region Champs
        [SerializeField] private Boat.Boat boat;
        //INSPECTOR
        [SerializeField] private List<Spawner> spawners = new List<Spawner>();
        [SerializeField] private Transform playerUI;

        [SerializeField] Crew crew;
        [SerializeField] GameObject _characterSpawner;
        [SerializeField] int _testPoints;
        [SerializeField] float _interval;
        [SerializeField] private OverlayFollowObject followPlayer;

        //PRIVATES
        GameObject _prefabCharacter;
        Second _crewMemberScriptable;
        int _crewMemberCount;
        //PUBLICS
        public Crew Crew { get => crew; set => crew = value; }
        public Second CrewMemberScriptable { get => _crewMemberScriptable; set => _crewMemberScriptable = value; }
        #endregion

        #region Unity LifeCycle

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat.Boat>();
        }
        void Start()
        {
            Crew = boat.Crew;
            _crewMemberCount = crew.EmployedSeconds.Count;
            SpawnCharacters();
        }

        #endregion
        #region Methods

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
            for (int i = 0; i < _crewMemberCount; i++)
            {

                _crewMemberScriptable = crew.EmployedSeconds[i];
                _prefabCharacter = _crewMemberScriptable.PrefabCharacter;

                Spawner spawner = GetAvailableSpawner();
                GameObject instantiate_character;

                if (spawner == null)
                {
                    instantiate_character = Instantiate(_prefabCharacter, transform.position, Quaternion.identity);
                }
                else
                {
                    instantiate_character = Instantiate(_prefabCharacter, spawner.transform.position, Quaternion.identity);
                }

                OverlayFollowObject instance_player_follow = Instantiate(followPlayer, playerUI);

                instance_player_follow.FollowObject(instantiate_character.transform);

                CrewMemberComponent crewMemberComponent = instantiate_character.GetComponentInChildren<CrewMemberComponent>();

    
                    // Ajouter le composant ScriptableObject au GameObject "Graphics"
                    if (_crewMemberScriptable != null && crewMemberComponent != null)
                    {
                        crewMemberComponent.SetupCrewMember(_crewMemberScriptable);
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