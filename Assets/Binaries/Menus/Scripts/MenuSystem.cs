using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Xml;
using TMPro;
using UnityEngine.SceneManagement;
using Managers;

namespace Menu
{
    public class MenuSystem : MonoBehaviour
    {
        //~~PRIMARY GAMEOBJECT~~//
        [Header("PRIMARY COMPONENTS")]
        [SerializeField] GameObject _menu;
        [SerializeField] GameObject _options;
        [SerializeField] GameObject _message;
        [SerializeField] Button _continueButton;

        // Ajoutez la référence au CanvasScaler
        [SerializeField] CanvasScaler canvasScaler;

        [Header("LEVELS TEXT COMPONENTS")]
        [SerializeField] SceneKey.SceneKeyTag _level;

        //~~SOUND~~//
        [Header("SOUND COMPONENTS")]
        [SerializeField] private AudioMixer masterMixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider SFXSlider;
        [SerializeField] private Slider MasterSlider;

        //~~LANGAGE~~//
        [Header("LANGUAGE COMPONENTS")]
        [SerializeField] private Dropdown _dropDown;
        [SerializeField] private int _DropDownValue;
        string TitleID { get; set; }
        XmlDocument _langueDataEN;
        XmlDocument _langueDataFR;
        [SerializeField] TextAsset _textAssetEN;
        [SerializeField] TextAsset _textAssetFR;

        //~~TEXT Main Menu~~//
        [Header("MENU TEXT COMPONENTS")]
        [SerializeField] private TMP_Text _newGame_Title;
        [SerializeField] private TMP_Text _continue_Title;
        [SerializeField] private TMP_Text _shop_Title;
        [SerializeField] private TMP_Text _option_Title;

        //~~TEXT Option Menu~~//
        [Header("OPTIONS TEXT COMPONENTS")]
        [SerializeField] private TMP_Text _titleOption;
        [SerializeField] private TMP_Text _volumeMaster_Title;
        [SerializeField] private TMP_Text _volumeMusic_Title;
        [SerializeField] private TMP_Text _volumeSFX_Title;
        [SerializeField] private TMP_Text _language_Title;
        [SerializeField] private TMP_Text _back_Title;

        private void Start()
        {
            AdjustUIForScreenSize();  // Appelez cette méthode au démarrage

            if (_menu.activeSelf == false)
            {
                _options.SetActive(false);
                _message.SetActive(false);
                _menu.SetActive(true);
            }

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
            //     _continueButton.interactable = false;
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
            _langueDataEN = new XmlDocument();
            _langueDataEN.LoadXml(_textAssetEN.text);

            _langueDataFR = new XmlDocument();
            _langueDataFR.LoadXml(_textAssetFR.text);
        }

        public void SetLanguage()
        {
            _DropDownValue = _dropDown.value;
            if (_DropDownValue == 0)
            {
                // Main Menu //
                XmlNode xmlNodeMain = _langueDataEN.SelectSingleNode("/English/MainMenu");
                _newGame_Title.text = xmlNodeMain["New_Game"].InnerText;
                _continue_Title.text = xmlNodeMain["Continu"].InnerText;
                _shop_Title.text = xmlNodeMain["Shop"].InnerText;
                _option_Title.text = xmlNodeMain["Option"].InnerText;

                // Option Menu //
                XmlNode xmlNodeOption = _langueDataEN.SelectSingleNode("/English/OptionMenu");
                _titleOption.text = xmlNodeOption["Option_Title"].InnerText;
                _volumeMaster_Title.text = xmlNodeOption["MasterVolume"].InnerText;
                _volumeMusic_Title.text = xmlNodeOption["MusicVolume"].InnerText;
                _volumeSFX_Title.text = xmlNodeOption["SFXVolume"].InnerText;
                _language_Title.text = xmlNodeOption["SelectLanguage"].InnerText;
                _back_Title.text = xmlNodeOption["BackMainMenu"].InnerText;
            }
            if (_DropDownValue == 1)
            {
                // Main Menu //
                XmlNode xmlNodeMain = _langueDataFR.SelectSingleNode("/Français/MainMenu");
                _newGame_Title.text = xmlNodeMain["New_Game"].InnerText;
                _continue_Title.text = xmlNodeMain["Continu"].InnerText;
                _shop_Title.text = xmlNodeMain["Shop"].InnerText;
                _option_Title.text = xmlNodeMain["Option"].InnerText;

                // Option Menu //
                XmlNode xmlNodeOption = _langueDataFR.SelectSingleNode("/Français/OptionMenu");
                _titleOption.text = xmlNodeOption["Option_Title"].InnerText;
                _volumeMaster_Title.text = xmlNodeOption["MasterVolume"].InnerText;
                _volumeMusic_Title.text = xmlNodeOption["MusicVolume"].InnerText;
                _volumeSFX_Title.text = xmlNodeOption["SFXVolume"].InnerText;
                _language_Title.text = xmlNodeOption["SelectLanguage"].InnerText;
                _back_Title.text = xmlNodeOption["BackMainMenu"].InnerText;
            }
        }

        public void NewGame()
        {
            LoadType.Instance._isNewGame = true;
            LoadType.Instance._loadFromMenu = true;
           // SaveManager.Instance.ResetGame();
            SceneTransitionManager.Instance.StartScene(_level);
        }

        public void Continue()
        {
            LoadType.Instance._isNewGame = false;
            LoadType.Instance._loadFromMenu = true;
            SceneTransitionManager.Instance.StartScene(_level);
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
