using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;

namespace Boat.UI
{
    public class BoatUIManager : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Boat boat;

        [Header("UI Bot")]
        [SerializeField] private List<RectTransform> uiToHideBot = new List<RectTransform>();
        [SerializeField] private List<RectTransform> uiToShowBot = new List<RectTransform>();

        [Header("UI Player")]
        [SerializeField] private List<RectTransform> uiPlayer = new List<RectTransform>();

        private List<RectTransform> stackUI = new List<RectTransform>();

        [Header("UI")]
        [SerializeField] private ProgressBar hpBar;
        [SerializeField] private Vector2 enemyPositionHPBar = new Vector2(-175, -50);
        [SerializeField] private Vector2 playerPositionHPBar = new Vector2(175, -50);

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat>();

        }

        private void Awake()
        {
            boat = GetComponentInParent<Boat>();
        }

        private void Start()
        {
            if (boat.IsBot)
            {
                hpBar.GetComponent<RectTransform>().anchoredPosition = enemyPositionHPBar;
                BotHideAllUI();
            }
            else
            {
                ShowHealth();
                hpBar.GetComponent<RectTransform>().anchoredPosition = playerPositionHPBar;
            }
        }

        #endregion

        #region Bot

        public void BotHideAllUI()
        {
            foreach(RectTransform t in uiToHideBot)
            {
                t.gameObject.SetActive(false);
            }

            foreach (RectTransform t in uiToShowBot)
            {
                t.gameObject.SetActive(false);
            }
        }

        public void BotShowNecessaryUI()
        {
            foreach (RectTransform t in uiToShowBot)
            {
                t.gameObject.SetActive(true);
            }
        }

        public void ShowHealth()
        {
            hpBar.gameObject.SetActive(true);
        }

        public void HideHealth()
        {
            hpBar.gameObject.SetActive(false);
        }

        #endregion

        #region Player

        public void PlayerHideAllUI()
        {
            foreach (RectTransform t in uiPlayer)
            {
                if (t.gameObject.activeSelf)
                {
                    stackUI.Add(t);

                    t.gameObject.SetActive(false);
                }
            }
        }

        public void PlayerShowNecessaryUI()
        {
            ShowHealth();
        }

        #endregion

        #endregion
    }

}
