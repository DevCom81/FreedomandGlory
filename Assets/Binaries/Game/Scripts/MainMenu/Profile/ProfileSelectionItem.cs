using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu
{
    public class ProfileSelectionItem : MonoBehaviour
    {
        #region Fields
        [SerializeField] public Button newProfileButton;
        [SerializeField] public Button selectProfileButton;
        [SerializeField] public Button deleteProfileButton;
        [SerializeField] public GameObject info;
        [SerializeField] public TMP_Text capName;
        [SerializeField] public TMP_Text shipName;
        [SerializeField] public TMP_Text sceneName;
        [SerializeField] public TMP_Text chapterName;
        #endregion

        #region Methods
        
        public void SetupProfilInfo(SO_ProfileData profile)
        {
            if(!profile.data.isUsed)
            {
                info.SetActive(false);
                newProfileButton.gameObject.SetActive(true);
                return;
            }

            info.SetActive(true);
            newProfileButton.gameObject.SetActive(false);
            capName.text = profile.data.captainName;
            shipName.text = profile.data.shipName;
            sceneName.text = profile.data.currentSceneTitle;
            chapterName.text = ": Chapitre "+profile.data.currentChapterId;
        }
        public void DeleteProfile(SO_ProfileData profile)
        {
            profile.data.isUsed = false;
            profile.data.captainName = "Captaine";
            profile.data.shipName = "Navire";
            profile.data.currentAdventureId = 0;
            profile.data.currentChapterId = 0;
            SetupProfilInfo(profile);
        }
        #endregion
    }
}
