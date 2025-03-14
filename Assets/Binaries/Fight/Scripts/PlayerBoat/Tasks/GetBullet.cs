using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using Managers;
using interactable;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace Tools
{
    public class GetBullet : MonoBehaviour, ITaskable
    {
        #region Champs
        //INSPECTOR
        [SerializeField] CoroutinesStates _coroutines;
        //PRIVATES
        Coroutine _getBulletCoroutine;
        //PUBLICS
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        // Update is called once per frame
        #endregion
        #region Methods
        public void GetBulletInArms(Task task)
        {
            if (task.CrewMember.HasBulletInHands == false)
            {
                task.Stage = ETaskStage.SETUP;
                _getBulletCoroutine = StartCoroutine(_coroutines.GetBulletInArmsCoroutines(task));
            }
            else
            {
                return;
            }
        }

        public void PerformTask(Task task)
        {
            GetBulletInArms(task);
        }
        #endregion
        #region Coroutines
        #endregion
    }
}