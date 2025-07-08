using UnityEngine;

namespace Fight
{
    public class RandomManager : SystemManager
    {
        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);
            Random.InitState(gameManager.GameData.RandomnessSeed);
        }
    }
}