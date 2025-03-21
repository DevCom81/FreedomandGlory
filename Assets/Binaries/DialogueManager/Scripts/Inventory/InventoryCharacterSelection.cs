using System.Collections.Generic;
using Boat.Parts;
using CrewManagement;
using MyNameSpace;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace InventoryManagement
{
    public class InventoryCharacterSelection : MonoBehaviour
    {
        #region Field
        [Header("Data")]
        [SerializeField] Crew crew;
        [SerializeField] GameObject characterInventoryViewPrefab;
        public UsableItemData item;
        [Header("UI")]
        [SerializeField] public GameObject canvas;
        [SerializeField] private Button quitButton;
        [SerializeField] private Image itemImage;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private Transform scrollViewContentTransform;

        private List<CharacterInventoryView> characterViews = new List<CharacterInventoryView>();
        public UnityEvent onCharacterSelectionClosed = new UnityEvent();
        #endregion

        #region Methods
        public void Init()
        {
            canvas.SetActive(true);

            quitButton.onClick.AddListener(CloseSelection);

            itemImage.sprite = item.sprite;
            itemName.text = item.itemName;

            PopulateCharacterSelection();  
        }
        private void PopulateCharacterSelection()
        {
            foreach (CharacterInventoryView characterSelectionView in characterViews)
            {
                Destroy(characterSelectionView.gameObject);
            }
            characterViews.Clear();

            foreach (Second s in crew.EmployedSeconds)
            {
               
                GameObject newInventoryCharacterItem = Instantiate(characterInventoryViewPrefab, scrollViewContentTransform);
                CharacterInventoryView newInventoryCharacterView = newInventoryCharacterItem.GetComponentInChildren<CharacterInventoryView>();
                newInventoryCharacterView.Init(s);
                newInventoryCharacterView.selectButton.onClick.AddListener(() => {ApplyItem(item, s);});
                characterViews.Add(newInventoryCharacterView);
            }
        }
        public void CloseSelection()
        {
            canvas.SetActive(false);
            onCharacterSelectionClosed.Invoke();
        }
        public void ApplyItem(UsableItemData item, Second second)
        {
            switch(item.eSecondStat)
            {
                case ESecondStat.HEALTH :
                    // If no need to heal, keep item
                    if (second.GetHealth() >= 100)
                        break;

                    second.AddHealth(item.value);
                    crew.data.inventory.UseItem(item.itemId);
                    if (crew.data.inventory.GetItemAmount(item.itemId) <= 0)
                    {
                        CloseSelection();
                    }
                break;
            }
            PopulateCharacterSelection();
        } 
        #endregion

    }
}