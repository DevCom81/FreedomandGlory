using System.Collections.Generic;
using Narration;
using UnityEngine;
using UnityEngine.Playables;
using MyNameSpace;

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

        private const int DefaultResourcePerBarrel = 10;

        public bool inputEnabled { get; private set; } = true;

        public BarrelDraggable currentDrag;
        public BarrelPlacementSlot hoverHolder;

        [SerializeField] private BarrelPlacementSlot[] allHolders;
        [SerializeField] private BarrelType[] requiredBarrels;

        private Dictionary<BarrelType, int> barrelCheck = new();

        [SerializeField] private BarrelPlacementUI placementUI;
        [SerializeField] private ConfirmationUI confirmationUI;
        [SerializeField] private BarrelPlacementConfirmationDataUI confirmationDataUI;

        [SerializeField] private SceneLoader.Scene battleScene;

        [SerializeField] private SO_NarrationData sO_NarrationData;
        [SerializeField] private SO_ChapterData sO_ChapterData;
        [SerializeField] private SO_BattleResult sO_BattleResult;

        [SerializeField] private PlayableDirector playableDirector;

        [SerializeField] private SFX yarrrr;
        [SerializeField] private Music prrrr;

        private const string DebugMessageBarrelMissing = "Missing barrel of type: ";

        void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            ResourceManager.EnsureExists();
            placementUI.Show();
            confirmationUI.Hide();
            placementUI.OnSaveClicked += Save;
            confirmationUI.OnYesClicked += () => { PlayCutscene(); };
            confirmationUI.OnNoClicked += () => { confirmationUI.Hide(); inputEnabled = true; placementUI.Show(); };
            NotifySlotChanged();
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
                if(barrelCheck.ContainsKey(holder.Save()))
                {
                    barrelCheck[holder.Save()]++;
                }
                else
                {
                    barrelCheck[holder.Save()] = 1;
                }
            }

            if (CheckCompletion(out BarrelType missingType))
            {
                OpenConfirmation();
            }
            else
            {
                placementUI.SetInfoText(DebugMessageBarrelMissing + missingType);
                BarrelPlacementData.ClearData();
            }
        }

        private void ResetCheck()
        {
            barrelCheck.Clear();
        }

        private bool CheckCompletion(out BarrelType missingType)
        {
            foreach (var type in requiredBarrels)
            {
                if (!barrelCheck.ContainsKey(type) || barrelCheck[type] == 0)
                {
                    missingType = type;
                    return false;
                }
            }

            missingType = BarrelType.None;
            return true;
        }

        private void OpenConfirmation()
        {
            placementUI.Hide();
            inputEnabled = false;
            confirmationUI.Show();

            int perBarrel = ResourceManager.Instance != null
                ? ResourceManager.Instance.ResourcePerBarrel
                : DefaultResourcePerBarrel;

            int woodBarrels = barrelCheck.ContainsKey(BarrelType.Wood) ? barrelCheck[BarrelType.Wood] : 0;
            int cannonBarrels = barrelCheck.ContainsKey(BarrelType.Cannonball) ? barrelCheck[BarrelType.Cannonball] : 0;
            int waterBarrels = barrelCheck.ContainsKey(BarrelType.Water) ? barrelCheck[BarrelType.Water] : 0;

            int woodTotal = woodBarrels * perBarrel;
            int cannonTotal = cannonBarrels * perBarrel;
            int waterTotal = waterBarrels * perBarrel;

            confirmationDataUI.SetBarrelValue(woodTotal, cannonTotal, waterTotal);

            confirmationDataUI.HideEmptySlotText();

            foreach (var holder in allHolders)
            {
                if (holder.IsEmpty())
                {
                    confirmationDataUI.ShowEmptySlotText();
                    break;
                }
            }
        }

        private void PlayCutscene()
        {
            placementUI.Hide();
            confirmationUI.Hide();
            if (playableDirector)
            {
                playableDirector.Play();
            }
            else
            {
                LaunchScene();
            }
        }

        public void LaunchScene()
        {
            SceneLoader.Load(battleScene);
        }

        public void PlayAudio()
        {
            if (yarrrr)
                yarrrr.enabled = true;
            if (prrrr)
                prrrr.PlayMusic();
        }

        public void NotifySlotChanged()
        {
            int wood = 0, cannon = 0, water = 0;

            int valuePerBarrel = ResourceManager.Instance != null
                ? ResourceManager.Instance.ResourcePerBarrel
                : DefaultResourcePerBarrel;

            foreach (var holder in allHolders)
            {
                switch (holder.CurrentType)
                {
                    case BarrelType.Wood:
                        wood += valuePerBarrel;
                        break;

                    case BarrelType.Cannonball:
                        cannon += valuePerBarrel;
                        break;

                    case BarrelType.Water:
                        water += valuePerBarrel;
                        break;
                }
            }

            placementUI.SetResourceValues(cannon, wood, water);
        }
    }
}
