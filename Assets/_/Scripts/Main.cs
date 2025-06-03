using UnityEngine;

public class Main : MonoBehaviour
{
    [field: SerializeField] public SystemGameManager GameManager { get; private set; }
    
    void Awake()
    {
        GameManager.Initialize(null);
    }
}
