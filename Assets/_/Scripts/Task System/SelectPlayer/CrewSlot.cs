using UnityEngine;
using Fight;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class CrewSlot : MonoBehaviour
{
    [Header("Crew Selection")]
    [Tooltip("Index of the crew prefab to spawn from the array below.")]
    public int crewIndex = 0;

    [Tooltip("List of possible crew prefabs. Index is chosen by 'crewIndex'.")]
    public GameObject[] crewPrefabs;

    [Header("Team Affiliation")]
    [Tooltip("Indique si ce slot d'équipage appartient au joueur ou à l'ennemi.")]
    public TeamAffiliation teamAffiliation = TeamAffiliation.Player;

#if UNITY_EDITOR
    private bool _pendingRefresh = false;

    private void OnValidate()
    {
        if (Application.isPlaying)
            return;

        if (!_pendingRefresh)
        {
            _pendingRefresh = true;
            EditorApplication.delayCall += RefreshInEditor;
        }
    }

    private void RefreshInEditor()
    {
        _pendingRefresh = false;

        if (this == null)
            return;

        if (Application.isPlaying)
            return;

        if (PrefabUtility.IsPartOfPrefabAsset(gameObject) || EditorUtility.IsPersistent(gameObject))
        {
            return;
        }

        if (crewPrefabs == null || crewPrefabs.Length == 0)
        {
            ClearChildrenImmediate();
            return;
        }

        if (crewIndex < 0 || crewIndex >= crewPrefabs.Length)
        {
            Debug.LogWarning($"[CrewSlot] crewIndex {crewIndex} is out of range on {name}. Clearing slot.");
            ClearChildrenImmediate();
            return;
        }

        GameObject prefabToSpawn = crewPrefabs[crewIndex];

        if (prefabToSpawn == null)
        {
            Debug.LogWarning($"[CrewSlot] crewPrefabs[{crewIndex}] is null on {name}. Clearing slot.");
            ClearChildrenImmediate();
            return;
        }

        ClearChildrenImmediate();

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabToSpawn, this.transform);

        Transform t = instance.transform;
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;
        t.localScale   = Vector3.one;
    }

    private void ClearChildrenImmediate()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            DestroyImmediate(child.gameObject);
        }
    }
#endif
}
