using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace MyNameSpace
{
    public class Initoader : MonoBehaviour
    {
        #region Champs
	    //INSPECTOR
	    //PRIVATES
	    //PUBLICS
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
    
        void Awake()
        {
            if (!GameObject.FindGameObjectWithTag("MusicPlayer"))
                SceneManager.LoadScene("Init");
        }
        // Update is called once per frame
	    // FixeUpdate
        #endregion
        #region Methods
        #endregion
    }
}