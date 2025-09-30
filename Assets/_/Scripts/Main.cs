using NaughtyAttributes;
using UnityEngine;

public class Main : MonoBehaviour
{
    [field: SerializeField] public SystemGameManager GameManager { get; private set; }

    void Awake()
    {
        Random.InitState(0);
        GameManager.Initialize(null);
    }
}
