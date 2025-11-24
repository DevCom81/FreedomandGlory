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
    public class BarrelPlacementManager : MonoBehaviour
    {
        public static BarrelPlacementManager Instance;

        [Header("Current Drag Info")]
        public BarrelDraggable currentDrag;
        public BarrelPlacementSlot hoverHolder;

        [Header("Placement Settings")]
        [SerializeField] private BarrelPlacementSlot[] allHolders;
        [SerializeField] private BarrelType[] requiredBarrels;

        private Dictionary<BarrelType, bool> barrelCheck = new();

        [Header("UI References")]
        [SerializeField] private BarrelPlacementUI placementUI;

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
            BarrelPlacementData.ClearData();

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
                BarrelPlacementData.ClearData();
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
