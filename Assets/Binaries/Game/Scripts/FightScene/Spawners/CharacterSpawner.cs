using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using CrewManagement;
using Unity.AI.Navigation;
using UnityEngine.AI;
using StateMachine;


namespace Spawner_Legacy
{
    public class CharactersSpawner : MonoBehaviour
    {
        #region Fields

        [Header("Components")]
        [SerializeField] private Crew crew;
        [SerializeField] private GameObject characterSpawner;

        [Header("Settings")]
        [SerializeField] private int testPoints;
        [SerializeField] private float interval;

        private NavMeshSurface navMeshSurface;
        private Vector3 meshMinBounds;
        private Vector3 meshMaxBounds;
        private Vector3 finalPosition;
        private GameObject instantiateCharacter;
        private GameObject prefabCharacter;
        private Second crewMemberScriptable;
        private Animator animator;
        private int crewMemberCount;

        #endregion

        #region Properties

        public Crew Crew { get => crew; set => crew = value; }
        public Second CrewMemberScriptable { get => crewMemberScriptable; set => crewMemberScriptable = value; }
        public NavMeshSurface NavMeshSurface { get => navMeshSurface; set => navMeshSurface = value; }

        #endregion

        #region Methods

        #region Unity LifeCycle

        private void Awake()
        {
            GameObject playerBoat = GameObject.Find("PlayerBoat");
            navMeshSurface = playerBoat.GetComponent<NavMeshSurface>();
        }

        private void Start()
        {
            crewMemberCount = crew.data.employedSeconds.Count;
            CalculateNavMeshBounds();
            SpawnCharacters();
        }


        #region Default Informations

        void Reset()
        {
            testPoints = 500;
            interval = 10.0f;
            finalPosition = Vector3.zero;
        }

        #endregion

        #endregion


        private void CalculateNavMeshBounds()
        {
            if (navMeshSurface != null)
            {
                meshMinBounds = navMeshSurface.navMeshData.sourceBounds.min;
                meshMaxBounds = navMeshSurface.navMeshData.sourceBounds.center;
                //Debug.Log($"Min Bound = {meshMinBounds} / Max Bound = {meshMaxBounds}");

            }
            //else
            //{
            //    Debug.LogError("NavMeshSurface is not assigned.");
            //}
        }

        private void SpawnCharacters()
        {
            // lecture de la liste Crew.CrewMembers
            for (int i = 0; i < crewMemberCount; i++)
            {
                Vector3 randomPosition = GetRandomPointOnNavMesh();
                if (randomPosition != Vector3.zero)
                {
                    // R�cup�rer le scriptableObject de la liste
                    crewMemberScriptable = crew.data.employedSeconds[i];
                    prefabCharacter = crewMemberScriptable.PrefabCharacter;
                    instantiateCharacter = Instantiate(prefabCharacter, randomPosition, Quaternion.identity);

                    // Configure le personnage ici, par exemple en ajoutant des composants ou en le parentant � characterSpawner
                    instantiateCharacter.transform.SetParent(characterSpawner.transform);
                    Transform brainTransform = instantiateCharacter.transform.Find("Brain");

                    if (brainTransform != null)
                    {
                        GameObject brain = brainTransform.gameObject;

                        // Ajouter le composant ScriptableObject au GameObject "Graphics"
                        if (crewMemberScriptable != null)
                        {
                            //supposons que tu veux ajouter une r�f�rence au ScriptableObject sur un script sp�cifique attach� � "Graphics"
                            CrewMemberComponent crewMemberComponent = brain.AddComponent<CrewMemberComponent>();
                            crewMemberComponent.SetupCrewMember(crewMemberScriptable);
                        }
                        else
                        {
                            Debug.LogError($"ScriptableObject for crew member {i} is null.");
                        }
                    }
                    else
                    {
                        Debug.LogError($"Graphics child not found in instantiated character {instantiateCharacter.name}.");
                    }

                }
            }
        }
        // Get  random vector to the NavMeshSurface
        private Vector3 GetRandomPointOnNavMesh()
        {
            for (int i = 0; i < testPoints; i++) // test to find a valid point
            {
                Vector3 randomPoint = new Vector3(
                    Random.Range(meshMinBounds.x, meshMaxBounds.x),
                    0, // The height will be determined by the NavMesh
                    Random.Range(meshMinBounds.z, meshMaxBounds.z)
                );

                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomPoint, out hit, interval, NavMesh.AllAreas))
                {
                    //Debug.Log($"Found valid point on NavMesh: {hit.position}");
                    finalPosition = hit.position;
                    break; // Sortir de la boucle d�s qu'un point valide est trouv�
                }
            }

            //Debug.LogError("Could not find a valid position on the NavMesh.");
            if (finalPosition == Vector3.zero)
            {
                Debug.LogWarning("Could not find a valid position on the NavMesh, using a default or fallback position.");
            }

            return finalPosition;
        }

        #endregion
    }
}