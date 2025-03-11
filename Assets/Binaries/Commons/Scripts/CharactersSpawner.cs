using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.Collections.Generic;
using CrewManagement;
using Unity.AI.Navigation;
using UnityEngine.AI;


namespace StateMachine
{
    public class CharactersSpawner : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] Crew _crew;
        [SerializeField] GameObject _characterSpawner;
        [SerializeField] int _testPoints;
        [SerializeField] float _interval;
        //PRIVATES
        NavMeshSurface _navMeshSurface;
        Vector3 _meshMinBounds;
        Vector3 _meshMaxBounds;
        Vector3 _finalPosition;
        GameObject _instantiateCharacter;
        GameObject _prefabCharacter;
        Second _crewMemberScriptable;
        Animator _animator;
        int _crewMemberCount;
        //PUBLICS
        public Crew Crew { get => _crew; set => _crew = value; }
        public Second CrewMemberScriptable { get => _crewMemberScriptable; set => _crewMemberScriptable = value; }
        public NavMeshSurface NavMeshSurface { get => _navMeshSurface; set => _navMeshSurface = value; }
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
        // Start is called before the first frame update
    
        void Awake()
        {
            /*GameObject playerBoat = GameObject.Find("PlayerBoat");
            _navMeshSurface = playerBoat.GetComponent<NavMeshSurface>();*/
        }
        void Start()
        {
            _crewMemberCount = _crew.EmployedSeconds.Count;
            CalculateNavMeshBounds();
            SpawnCharacters();
        }

        // Update is called once per frame
        #endregion
        #region Methods
        private void CalculateNavMeshBounds()
        {
            if (_navMeshSurface != null)
            {
                _meshMinBounds = _navMeshSurface.navMeshData.sourceBounds.min;
                _meshMaxBounds = _navMeshSurface.navMeshData.sourceBounds.center;
                //Debug.Log($"Min Bound = {_meshMinBounds} / Max Bound = {_meshMaxBounds}");

            }
            //else
            //{
            //    Debug.LogError("NavMeshSurface is not assigned.");
            //}
        }

        private void SpawnCharacters()
        {
            // lecture de la liste Crew.CrewMembers
            for (int i = 0; i < _crewMemberCount; i++)
            {
                /*Vector3 randomPosition = GetRandomPointOnNavMesh();
                if (randomPosition != Vector3.zero)
                {
                    // Récupérer le scriptableObject de la liste
                    _crewMemberScriptable = _crew.EmployedSeconds[i];
                    _prefabCharacter = _crewMemberScriptable.PrefabCharacter;
                    _instantiateCharacter = Instantiate(_prefabCharacter, randomPosition, Quaternion.identity);

                    // Configure le personnage ici, par exemple en ajoutant des composants ou en le parentant à _characterSpawner
                    _instantiateCharacter.transform.SetParent(_characterSpawner.transform);
                    Transform brainTransform = _instantiateCharacter.transform.Find("Brain");

                    if (brainTransform != null)
                    {
                        GameObject brain = brainTransform.gameObject;

                        // Ajouter le composant ScriptableObject au GameObject "Graphics"
                        if (_crewMemberScriptable != null)
                        {
                            //supposons que tu veux ajouter une référence au ScriptableObject sur un script spécifique attaché à "Graphics"
                            CrewMemberComponent crewMemberComponent = brain.AddComponent<CrewMemberComponent>();
                            crewMemberComponent.SetupCrewMember(_crewMemberScriptable);    
                        }
                        else
                        {
                            Debug.LogError($"ScriptableObject for crew member {i} is null.");
                        }
                    }
                    else
                    {
                        Debug.LogError($"Graphics child not found in instantiated character {_instantiateCharacter.name}.");
                    }
                
                }
                */

                _crewMemberScriptable = _crew.EmployedSeconds[i];
                _prefabCharacter = _crewMemberScriptable.PrefabCharacter;
                _instantiateCharacter = Instantiate(_prefabCharacter, transform.position, Quaternion.identity);

                Transform brainTransform = _instantiateCharacter.transform.Find("Brain");

                if (brainTransform != null)
                {
                    GameObject brain = brainTransform.gameObject;

                    // Ajouter le composant ScriptableObject au GameObject "Graphics"
                    if (_crewMemberScriptable != null)
                    {
                        //supposons que tu veux ajouter une référence au ScriptableObject sur un script spécifique attaché à "Graphics"
                        CrewMemberComponent crewMemberComponent = brain.AddComponent<CrewMemberComponent>();
                        crewMemberComponent.SetupCrewMember(_crewMemberScriptable);
                    }
                    else
                    {
                        Debug.LogError($"ScriptableObject for crew member {i} is null.");
                    }
                }
                else
                {
                    Debug.LogError($"Graphics child not found in instantiated character {_characterSpawner.name}.");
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