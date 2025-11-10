using Narration;
using NaughtyAttributes;
using UnityEngine;

public class Main : MonoBehaviour
{
    [field: SerializeField] public SystemGameManager GameManager { get; private set; }
    [field: SerializeField] public NarrationManager NarrationManager { get; private set; }
    [field: SerializeField] public int gameStage = 0;

    void Awake()
    {
        Random.InitState(0);
        if (gameStage == 0)
            GameManager.Initialize(null);
        else if (gameStage == 1)
            NarrationManager.Initialize(null);
    }
}
