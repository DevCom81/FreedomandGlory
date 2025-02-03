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
using Tools;


namespace interactable
{
    public interface ITaskable
    {
        #region Methods
        void PerformTask(Task task);
        #endregion
    }
}