using Attributes;
using Managers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat
{
    public class BoatDisplay : MonoBehaviour
    {
        #region Fields

        [SerializeField] private List<GameObject> gameObjects = new List<GameObject>();

        #endregion
        // Start is called before the first frame update
        void Start()
        {
            if(SceneTransitionManager.Instance.CurrentSceneKeyTag == SceneKey.SceneKeyTag.FIGHT)
            {
                HideGameObjects();
            }
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        [Button("Hide GameObjects")]
        public void HideGameObjects()
        {
            foreach (GameObject go in gameObjects)
            {
                go.GetComponent<MeshRenderer>().enabled = false;
            }
        }

        [Button("Show GameObjects")]
        public void ShowGameObjects()
        {
            foreach (GameObject go in gameObjects)
            {
                go.GetComponent<MeshRenderer>().enabled = true;
            }
        }
    }
}
