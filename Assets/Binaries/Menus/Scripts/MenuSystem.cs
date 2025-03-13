using Managers;
using System;
using System.Xml;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Menu
{
    public class MenuSystem : MonoBehaviour
    {
        //~~PRIMARY GAMEOBJECT~~//
        [Header("PRIMARY COMPONENTS")]
        [SerializeField] GameObject menu;
        [SerializeField] GameObject options;
        [SerializeField] GameObject message;
        [SerializeField] Button continueButton;

        // Ajoutez la référence au CanvasScaler
        [SerializeField] CanvasScaler canvasScaler;

        [Header("LEVELS TEXT COMPONENTS")]
        [SerializeField] SceneKey.SceneKeyTag level;

        //~~SOUND~~//
        [Header("SOUND COMPONENTS")]
        [SerializeField] private AudioMixer masterMixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider SFXSlider;
        [SerializeField] private Slider MasterSlider;

        //~~LANGAGE~~//
        [Header("LANGUAGE COMPONENTS")]
        [SerializeField] private Dropdown dropDown;
        [SerializeField] private int DropDownValue;
        string TitleID { get; set; }
        XmlDocument langueDataEN;
        XmlDocument langueDataFR;
        [SerializeField] TextAsset textAssetEN;
        [SerializeField] TextAsset textAssetFR;

        //~~TEXT Main Menu~~//
        [Header("MENU TEXT COMPONENTS")]
        [SerializeField] private TMP_Text newGameTitle;
        [SerializeField] private TMP_Text continueTitle;
        [SerializeField] private TMP_Text shopTitle;
        [SerializeField] private TMP_Text optionTitle;

        //~~TEXT Option Menu~~//
        [Header("OPTIONS TEXT COMPONENTS")]
        [SerializeField] private TMP_Text titleOption;
        [SerializeField] private TMP_Text volumeMasterTitle;
        [SerializeField] private TMP_Text volumeMusicTitle;
        [SerializeField] private TMP_Text volumeSFXTitle;
        [SerializeField] private TMP_Text languageTitle;
        [SerializeField] private TMP_Text backTitle;

        private void Start()
        {
            AdjustUIForScreenSize();  // Appelez cette méthode au démarrage

            if (PlayerPrefs.HasKey("musicVolume"))
            {
                LoadVolume();
            }
            else
            {
                SetMusicVolume();
                SetSFXVolume();
                SetMasterVolume();
            }
            // if (!SaveManager.Instance.HasSaveData())
            // {
            //     continueButton.interactable = false;
            // }
        }

        private void OnRectTransformDimensionsChange()
        {
            // Cette méthode est appelée automatiquement lorsque les dimensions du RectTransform changent
            AdjustUIForScreenSize();
        }

        private void AdjustUIForScreenSize()
        {
            float aspectRatio = (float)Screen.width / Screen.height;

            if (aspectRatio > 1.6f) // Pour les écrans larges (PC, Tablettes)
            {
                canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasScaler.referenceResolution = new Vector2(1920, 1080);
                canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                canvasScaler.matchWidthOrHeight = 0.5f; // équilibre entre largeur et hauteur
            }
            else // Pour les téléphones, ajuster en fonction du ratio d'aspect
            {
                canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasScaler.referenceResolution = new Vector2(1080, 1920);
                canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

                // Ajustement dynamique basé sur le ratio d'aspect
                if (aspectRatio < 0.5f) // Très étroit, comme les téléphones récents
                {
                    canvasScaler.matchWidthOrHeight = 1f; // Priorise la hauteur
                }
                else if (aspectRatio < 1.0f) // Téléphones plus communs
                {
                    canvasScaler.matchWidthOrHeight = 0.75f; // Légère préférence pour la hauteur
                }
                else
                {
                    canvasScaler.matchWidthOrHeight = 0.5f; // Équilibre pour les autres
                }
            }
        }

        public void OpenMenu()
        {

            options.SetActive(false);
            message.SetActive(false);
            menu.SetActive(true);

        }


        public void SetMusicVolume()
        {
            float volumeMusic = musicSlider.value;
            masterMixer.SetFloat("music", Mathf.Log10(volumeMusic) * 20);
            PlayerPrefs.SetFloat("musicVolume", volumeMusic);
        }

        public void SetSFXVolume()
        {
            float volumeSFX = SFXSlider.value;
            masterMixer.SetFloat("sfx", Mathf.Log10(volumeSFX) * 20);
            PlayerPrefs.SetFloat("sfxVolume", volumeSFX);
        }

        public void SetMasterVolume()
        {
            float volumeMaster = MasterSlider.value;
            masterMixer.SetFloat("master", Mathf.Log10(volumeMaster) * 20);
            PlayerPrefs.SetFloat("masterVolume", volumeMaster);
        }

        private void LoadVolume()
        {
            musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
            SFXSlider.value = PlayerPrefs.GetFloat("sfxVolume");
            MasterSlider.value = PlayerPrefs.GetFloat("masterVolume");
            SetMusicVolume();
            SetSFXVolume();
            SetMasterVolume();
        }

        private void Awake()
        {
            langueDataEN = new XmlDocument();
            langueDataEN.LoadXml(textAssetEN.text);

            langueDataFR = new XmlDocument();
            langueDataFR.LoadXml(textAssetFR.text);
        }

        public void SetLanguage()
        {
            DropDownValue = dropDown.value;
            if (DropDownValue == 0)
            {
                // Main Menu //
                XmlNode xmlNodeMain = langueDataEN.SelectSingleNode("/English/MainMenu");
                newGameTitle.text = xmlNodeMain["NewGame"].InnerText;
                continueTitle.text = xmlNodeMain["Continu"].InnerText;
                shopTitle.text = xmlNodeMain["Shop"].InnerText;
                optionTitle.text = xmlNodeMain["Option"].InnerText;

                // Option Menu //
                XmlNode xmlNodeOption = langueDataEN.SelectSingleNode("/English/OptionMenu");
                titleOption.text = xmlNodeOption["OptionTitle"].InnerText;
                volumeMasterTitle.text = xmlNodeOption["MasterVolume"].InnerText;
                volumeMusicTitle.text = xmlNodeOption["MusicVolume"].InnerText;
                volumeSFXTitle.text = xmlNodeOption["SFXVolume"].InnerText;
                languageTitle.text = xmlNodeOption["SelectLanguage"].InnerText;
                backTitle.text = xmlNodeOption["BackMainMenu"].InnerText;
            }
            if (DropDownValue == 1)
            {
                // Main Menu //
                XmlNode xmlNodeMain = langueDataFR.SelectSingleNode("/Français/MainMenu");
                newGameTitle.text = xmlNodeMain["NewGame"].InnerText;
                continueTitle.text = xmlNodeMain["Continu"].InnerText;
                shopTitle.text = xmlNodeMain["Shop"].InnerText;
                optionTitle.text = xmlNodeMain["Option"].InnerText;

                // Option Menu //
                XmlNode xmlNodeOption = langueDataFR.SelectSingleNode("/Français/OptionMenu");
                titleOption.text = xmlNodeOption["OptionTitle"].InnerText;
                volumeMasterTitle.text = xmlNodeOption["MasterVolume"].InnerText;
                volumeMusicTitle.text = xmlNodeOption["MusicVolume"].InnerText;
                volumeSFXTitle.text = xmlNodeOption["SFXVolume"].InnerText;
                languageTitle.text = xmlNodeOption["SelectLanguage"].InnerText;
                backTitle.text = xmlNodeOption["BackMainMenu"].InnerText;
            }
        }

        public void NewGame()
        {
            LoadType.Instance._isNewGame = true;
            LoadType.Instance._loadFromMenu = true;
            //SaveManager.Instance.ResetGame();
            SceneTransitionManager.Instance.StartScene(level);
        }

        public void Continue()
        {
            LoadType.Instance._isNewGame = false;
            LoadType.Instance._loadFromMenu = true;
            SceneTransitionManager.Instance.StartScene(level);
        }

        public void ViewUrl()
        {
            string url = "https://pillow-interactive.fr/";
            Application.OpenURL(url);
        }

        public void ViewLinkdIn()
        {
            string LinkdIn = "https://www.linkedin.com/company/pillow-intractive/";
            Application.OpenURL(LinkdIn);
        }
        public void ViewPatreon()
        {
            string LinkdIn = "https://www.patreon.com/PillowInteractive";
            Application.OpenURL(LinkdIn);
        }
        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
