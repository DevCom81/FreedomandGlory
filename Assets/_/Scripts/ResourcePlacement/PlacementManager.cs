using System.Collections.Generic;
using UnityEngine;

public enum BarrelType
{
    None,
    Wood,
    Cannonball,
    Water
}

namespace ResourcePlacement
{
    public class PlacementManager : MonoBehaviour
    {
        public static PlacementManager Instance;

        [Header("Current Drag Info")]
        public BarrelDraggable currentDrag;
        public PlacementHolder hoverHolder;

        [Header("Placement Settings")]
        [SerializeField] private PlacementHolder[] allHolders;
        [SerializeField] private BarrelType[] requiredBarrels;

        private Dictionary<BarrelType, bool> barrelCheck = new();

        [Header("UI References")]
        [SerializeField] private PlacementUI placementUI;

        void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            placementUI.OnSaveClicked += Save;
        }

        void Update()
        {
            if (currentDrag != null && Input.GetMouseButtonUp(0))
            {
                currentDrag.ForceMouseUp();
            }
        }

        private void Save()
        {
            ResetCheck();
            PlacementData.ClearData();

            foreach (var holder in allHolders)
            {
                barrelCheck[holder.Save()] = true;
            }

            if (CheckCompletion())
            {
                Debug.Log("Placement Complete!");
                LaunchScene();
            }
            else
            {
                Debug.Log("Placement Incomplete.");
                PlacementData.ClearData();
            }
        }

        private void ResetCheck()
        {
            barrelCheck.Clear();
        }

        private bool CheckCompletion()
        {
            foreach (var type in requiredBarrels)
            {
                if (!barrelCheck.ContainsKey(type))
                    return false;
                if (!barrelCheck[type])
                    return false;
            }
            return true;
        }

        private void LaunchScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("TestScene2");
        }
    }
}
