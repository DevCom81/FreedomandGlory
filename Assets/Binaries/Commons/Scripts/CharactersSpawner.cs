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
        //INSPECTOR
        [SerializeField] private List<Spawner> spawners = new List<Spawner>();
        [SerializeField] private Transform playerUI;

        [SerializeField] Crew _crew;
        [SerializeField] GameObject _characterSpawner;
        [SerializeField] int _testPoints;
        [SerializeField] float _interval;
        [SerializeField] private OverlayFollowObject followPlayer;

        //PRIVATES
        Vector3 _meshMinBounds;
        Vector3 _meshMaxBounds;
        Vector3 _finalPosition;
        GameObject _prefabCharacter;
        Second _crewMemberScriptable;
        Animator _animator;
        int _crewMemberCount;
        //PUBLICS
        public Crew Crew { get => _crew; set => _crew = value; }
        public Second CrewMemberScriptable { get => _crewMemberScriptable; set => _crewMemberScriptable = value; }
        #endregion
        #region Default Informations
        void Reset()
        {
            _testPoints = 500;
            _interval = 10.0f;
            _finalPosition = Vector3.zero;
        }
        #endregion
        #region Unity LifeCycle
    
   
        void Start()
        {
            _crewMemberCount = _crew.EmployedSeconds.Count;
            SpawnCharacters();
        }

        // Update is called once per frame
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

                _crewMemberScriptable = _crew.EmployedSeconds[i];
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
        // Get  random vector to the NavMeshSurface
        private Vector3 GetRandomPointOnNavMesh()
        {
            for (int i = 0; i < _testPoints; i++) // test to find a valid point
            {
                Vector3 randomPoint = new Vector3(
                    Random.Range(_meshMinBounds.x, _meshMaxBounds.x),
                    0, // The height will be determined by the NavMesh
                    Random.Range(_meshMinBounds.z, _meshMaxBounds.z)
                );

                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomPoint, out hit, _interval, NavMesh.AllAreas))
                {
                    //Debug.Log($"Found valid point on NavMesh: {hit.position}");
                    _finalPosition = hit.position;
                    break; // Sortir de la boucle dès qu'un point valide est trouvé
                }
            }

            //Debug.LogError("Could not find a valid position on the NavMesh.");
            if (_finalPosition == Vector3.zero)
            {
                Debug.LogWarning("Could not find a valid position on the NavMesh, using a default or fallback position.");
            }

            return _finalPosition;
        }
        #endregion
    }
}