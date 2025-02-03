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


namespace Managers
{
    public class RayCastTest : MonoBehaviour
    {
        #region Champs
        //INSPECTOR

        //PRIVATES

        //PUBLICS
        public Canvas canvas;  // Le canvas que vous souhaitez déplacer
        public TextMeshProUGUI tagDisplayText;  // Le texte UI (TMP) pour afficher le tag
        public LayerMask layerMask;  // Le layerMask pour le Raycast
        public UnityEngine.Events.UnityEvent onLeftClick; // L'événement à jouer lors du clic gauche

        #endregion
        #region Default Informations
        void Reset()
        {
        
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        // Update is called once per frame
        void Update()
        {
            Vector3 mousePosition = Input.mousePosition;

            // Convertir la position de l'écran en rayon dans le monde 3D
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            // Effectuer le raycast
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                // Déplacer le canvas à la position du hit
                canvas.transform.position = hit.point;

                // Afficher le tag du GameObject touché
                tagDisplayText.text = "Tag: " + hit.collider.tag;

                // Vérifier si le bouton gauche de la souris est cliqué
                if (Input.GetMouseButtonDown(0))
                {
                    // Jouer l'événement configuré pour le clic gauche
                    onLeftClick.Invoke();

                    // Optionnel : Afficher le nom de l'objet touché dans la console
                    Debug.Log("Object hit: " + hit.collider.gameObject.name);
                }
            }
            else
            {
                // Si rien n'est touché, effacez le texte ou affichez un message par défaut
                tagDisplayText.text = "No object hit";
            }
        }
        #endregion
        #region Coroutines
        #endregion
    }
}