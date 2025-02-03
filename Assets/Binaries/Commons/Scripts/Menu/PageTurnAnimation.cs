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
    public class PageTurnAnimation : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        public Material pageMaterial;
        public Texture frontTexture;
        public Texture backTexture;
        public Color edgeColor;
        public float turnDuration;
        //PRIVATES
        private float turnProgress;
        private bool isTurning = false;
        //PUBLICS

        #endregion
        #region Default Informations
        void Reset()
        {
            turnDuration = 2.0f;
            turnProgress = 0.0f;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            pageMaterial.SetTexture("_FrontTex", frontTexture);
            pageMaterial.SetTexture("_BackTex", backTexture);
            pageMaterial.SetColor("_EdgeColor", edgeColor);
        }

        // Update is called once per frame
        void Update()
        {
            if (isTurning)
            {
                turnProgress += Time.deltaTime / turnDuration;
                if (turnProgress >= 1.0f)
                {
                    turnProgress = 1.0f;
                    isTurning = false;
                }
                pageMaterial.SetFloat("_FoldAmount", turnProgress);
            }
        }
        #endregion
        #region Methods
        public void TurnPage()
        {
            if (!isTurning)
            {
                turnProgress = 0.0f;
                isTurning = true;
            }
        }
        #endregion


    }
}