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
using Managers;


namespace Effects_Legacy
{
    public class FireWorks : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Listes of GameObjects")]
        [SerializeField] List<GameObject> _fireworks = new List<GameObject>();
        [Header("Timer")]
        [SerializeField] float _minTimer;
        [SerializeField] float _maxTimer;
        [Header("Activation")]
        [SerializeField] bool _victory;
        [Header("Coroutines")]
        [SerializeField] CoroutinesStates _coroutinesStates;
        [SerializeField] GameManager _gameManager;
        //PRIVATES
        Coroutine _FireworksCoroutine;
        //PUBLICS
        public bool Victory { get => _victory; set => _victory = value; }
        public float MinTimer { get => _minTimer; set => _minTimer = value; }
        public float MaxTimer { get => _maxTimer; set => _maxTimer = value; }
        public List<GameObject> Fireworks { get => _fireworks; set => _fireworks = value; }
        #endregion
        #region Default Informations
        void Reset()
        {
            _victory = false;
            _minTimer = 0.5f;
            _maxTimer = 3f;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            _victory = false;

            // Verify if components are true
            // Vérifie si la liste _fireworks est vide
            if (_fireworks.Count == 0)
            {
                // Ajoute tous les GameObject enfants de cet objet à la liste _fireworks
                foreach (Transform child in transform)
                {
                    _fireworks.Add(child.gameObject);
                    //Debug.Log($"{child.gameObject.name} ajouté à la liste _fireworks.");
                }
            }

            // Vérifier si _coroutinesStates est déjà assigné via l'inspecteur
            if (_coroutinesStates == null)
            {
                // Rechercher le GameObject dans la hiérarchie avec un nom spécifique, par exemple "Coroutines"
                GameObject coroutinesObject = GameObject.Find("Coroutines");

                // Si le GameObject "Coroutines" est trouvé
                if (coroutinesObject != null)
                {
                    // Vérifier si le composant CoroutinesStates existe déjà sur cet objet
                    _coroutinesStates = coroutinesObject.GetComponent<CoroutinesStates>();

                    // Si le composant n'existe pas, l'ajouter
                    if (_coroutinesStates == null)
                    {
                        _coroutinesStates = coroutinesObject.AddComponent<CoroutinesStates>();
                        //Debug.Log("Composant CoroutinesStates ajouté au GameObject Coroutines.");
                    }
                }
                else
                {
                    Debug.LogWarning("GameObject 'Coroutines' non trouvé dans la hiérarchie.");
                }
            }
        }

        // Update is called once per frame
        void Update()
        {
           
        }
        #endregion
        #region Methods
        public void IsVicory(bool victory)
        {
            _victory = victory;
            if (_victory == true)
            {
                _FireworksCoroutine = StartCoroutine(_coroutinesStates.FireworksCoroutine(this));
            }
        }
        #endregion
        #region Coroutines
        #endregion
    }
}