using Attributes;
using Boat;
using Boat.Equipment;
using Managers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tasks
{
    public class FireCannonBallTask : Task
    {
        private Boat.Boat boat;

        [Header("Action Map")]
        [SerializeField] InputActionReference inputAction;

        [Header("Settings")]
        [SerializeField] private float offsetModifier = 5f;

        [SerializeField] private bool modeEasy;
         private bool isFire;

        [Header("Cannons")]
        [SerializeField] List<Cannon> cannons;

        [SerializeField] private LayerMask layerMask;

        [Header("Display Hit")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private TextMeshProUGUI tagDisplayText;

        protected override void Start()
        {
            base.Start();

            cannons = GetComponentsInChildren<Cannon>().ToList();
        }

        [Button("Get Cannons")]
        public void CaptureCannons()
        {
            cannons = GetComponentsInChildren<Cannon>().ToList();
        }

        [Button("Clear Cannons")]
        public void ClearCannons()
        {
            cannons.Clear();
        }


        public void Aim()
        {
            // Get touch or mouse position
            Vector3 mousePosition = Input.mousePosition;

            // Convert position to ray in the 3D world
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {

                if (modeEasy)
                {
                    canvas.transform.position = hit.point;
                    tagDisplayText.text = "Tag: " + hit.collider.name;
                }

                if (hit.collider != null)
                {
                    GameObject hitObject = hit.collider.gameObject;
                    Collider collider = hit.collider;
                    isFire = inputAction.action.WasPerformedThisFrame();
                    if (isFire)
                    {
                        StartCoroutine(ShootCoroutine(hit.transform));
                    }
                }
            }
        }

        public IEnumerator ShootCoroutine(Transform aimCursor)
        {
            BoatStats boat_stats = boat.Stats;

            foreach (var cannon in cannons)
            {
                if (cannon.gameObject.activeSelf && cannon.IsLoaded)
                {
                    //Debug.Log("j'ai encore = " + fire.ShipStatScriptable.CurrentAmmos);
                    //Debug.Log("j\'utilise max = " + fire.ShipStatScriptable.MaxFireAmmos);
                    //Debug.Log("je stock = " + fire.ShipStatScriptable.AmmunitionStorage);

                    // Calcul de la distance entre le canon et la cible
                    float distance = Vector3.Distance(cannon.CannonHole.position, aimCursor.position);

                    // Calcul de l'offset maximal en fonction de la distance et de la précision
                    // Si Accuracy = 1.0 => (1 - Accuracy) = 0 => pas d'offset
                    // Si Accuracy = 0.5 => (1 - 0.5) = 0.5 => offset plus important
                    float maxOffset = distance * (1f - boat_stats.Accuracy) * offsetModifier;

                    float randomY = Random.Range(-maxOffset, maxOffset);
                    float randomZ = Random.Range(-maxOffset, maxOffset);

                    // Création d'un vecteur 3 avec l'offset aléatoire
                    Vector3 offset = new Vector3(0f, randomY, randomZ);

                    cannon.Fire(aimCursor.position + offset);

                    // Utilisation d'une munition
                    boat_stats.UseAmmo();

                    // Attendre avant de recommencer la boucle
                    yield return new WaitForSeconds(boat_stats.FireRate);
                }
            }
        }
    }
}
