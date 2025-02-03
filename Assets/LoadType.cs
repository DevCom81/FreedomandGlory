using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Menu
{
    public class LoadType : MonoBehaviour
    {
        public static LoadType Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        public bool _isNewGame = true;
        public bool _loadFromMenu = false;
    }
}
