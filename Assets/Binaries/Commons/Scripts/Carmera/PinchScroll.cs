using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace RTS_Cam
{
    public class PinchScroll : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] float _speed;
        [SerializeField] InputAction _touch0;
	    //PRIVATES

	    //PUBLICS
  
        #endregion
        #region Default Informations
        void Reset()
        {
            _speed = 0.01f;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
    
        void Awake()
        {
        
        }
        void Start()
        {
            //MouseScroll
            var scrollAction = new InputAction(binding: "<mouse>/scroll");
            scrollAction.Enable();
            scrollAction.performed += ctx => CameraZoom(ctx.ReadValue<Vector2>().y * _speed);

            Debug.Log(_touch0.bindings[0].path);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

	    // Fi
	    void FixedUpdate()
        {
        
        }
        void LateUpdate()
        {
        
        }
        #endregion
        #region Methods
        void CameraZoom(float increment) => Camera.main.fieldOfView = Mathf.Clamp(Camera.main.fieldOfView + increment, 20, 60);
        #endregion
        #region Coroutines
	    IEnumerator EndCoroutine()
        {
            throw new NotImplementedException();   
        }
        #endregion
    }
}