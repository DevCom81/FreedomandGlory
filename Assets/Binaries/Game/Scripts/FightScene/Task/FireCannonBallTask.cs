using Attributes;
using Boat;
using Boat.Equipment;
using CameraTransition;
using Managers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Tasks
{
    [RequireComponent(typeof(ReloadCannonTask))]
    public class FireCannonBallTask : Task
    {
        #region Fields

        [SerializeField] private Boat.Boat boat;
        [SerializeField] private BoatStats boatStats; // TEMPO
        private ReloadCannonTask reloadCannonTask;

        [SerializeField] private CombatCameraManager combatCamChange;

        [Header("Action Map")]
        [SerializeField] private InputActionReference inputAction;

        [Header("Settings")]
        [SerializeField] private float timerAfterShoot = 2f;
        [SerializeField] private float offsetModifier = 5f;

        [SerializeField] private bool modeEasy;
        [SerializeField] private bool isActive = false;

         private bool isFiring;

        [Header("Button")]

        [SerializeField] private Button fireButton;

        [Header("Cannons")]
        [SerializeField] private List<Cannon> cannons = new List<Cannon>();

        [SerializeField] private LayerMask layerMask;

        [Header("Display Hit")]
        [SerializeField] private Texture2D cursorArrow;
        [SerializeField] private Texture2D cursorTarget;

        [SerializeField] private Canvas canvas;
        [SerializeField] private TextMeshProUGUI tagDisplayText;

        #endregion

        #region Properties

        public List<Cannon> Cannons { get { return cannons; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();
            OnTaskInitialized.AddListener(ShowButton);
            OnTaskCompleted.AddListener(StopAiming);
            OnTaskStopped.AddListener(HideButton);
            CaptureCannons();
            reloadCannonTask = GetComponent<ReloadCannonTask>();
            combatCamChange = CombatCameraManager.Instance;
        }

        private void Update()
        {
            if (isActive)
            {
                Aim();
            }
        }

        #endregion

        #region Editor Useful Methods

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

        #endregion

        #region Task

        protected override void CanPerformTask()
        {
            canPerformTask = reloadCannonTask.IsReloadDone;
        }

        #endregion

        #region Display Fire Button

        public void ShowButton()
        {
            fireButton.gameObject.SetActive(true);
        }

        public void HideButton()
        {
            fireButton.gameObject.SetActive(false);
        }

        #endregion

        #region Aim

        public void StartAiming()
        {
            isActive = true;
            combatCamChange.OnClick(true);
        }

        private void StopAiming()
        {
            ResetCursor();
            reloadCannonTask.IsReloadDone = false;
            HideButton();
            combatCamChange.OnClick(false);
            isActive = false;
        }

        private void SetCursorTarget()
        {
            Cursor.SetCursor(cursorTarget, Vector2.zero, CursorMode.ForceSoftware);
        }

        private void ResetCursor()
        {
            Cursor.SetCursor(cursorArrow, Vector2.zero, CursorMode.ForceSoftware);
        }

        public void Aim()
        {
            // Get touch or mouse position
            Vector3 mousePosition = Input.mousePosition;

            // Convert position to ray in the 3D world
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            ResetCursor();

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                if (modeEasy)
                {
                    canvas.transform.position = hit.point;
                    tagDisplayText.text = "Tag: " + hit.collider.name;
                }

                if (hit.collider != null)
                {
                    SetCursorTarget();
                    GameObject hitObject = hit.collider.gameObject;
                    Collider collider = hit.collider;
                    isFiring = inputAction.action.WasPerformedThisFrame();
                    if (isFiring)
                    {
                        //Debug.Log("Position : " + hit.transform.position);
                        StartCoroutine(ShootCoroutine(hit.transform));
                    }
                }
            }
        }

        public void FireCannons(Transform _aimCursor, bool _isPlayer = true)
        {
          
            BoatStats boat_stats = _isPlayer ? boatStats : FightManager.Instance.GetEnemyBoatStats(boatStats);
            float swiftness_enemy = FightManager.Instance.GetEnemyBoatStats(boat_stats).Swiftness;
            foreach (var cannon in cannons)
            {
                if (cannon.gameObject.activeSelf && cannon.IsLoaded)
                {
                    //Debug.Log("j'ai encore = " + fire.ShipStatScriptable.CurrentAmmos);
                    //Debug.Log("j\'utilise max = " + fire.ShipStatScriptable.MaxFireAmmos);
                    //Debug.Log("je stock = " + fire.ShipStatScriptable.AmmunitionStorage);

                    // Calcul de la distance entre le canon et la cible
                    float distance = Vector3.Distance(cannon.CannonHole.position, _aimCursor.position);

                    // Calcul de l'offset maximal en fonction de la distance et de la pr�cision
                    // Si Accuracy = 1.0 => (1 - Accuracy) = 0 => pas d'offset
                    // Si Accuracy = 0.5 => (1 - 0.5) = 0.5 => offset plus important
                    float maxOffset = distance * ((1f - boat_stats.Accuracy) + swiftness_enemy) * offsetModifier;

                    //Debug.Log("Boat Accuracy Enemy : " + boat_stats.Accuracy);
                    //Debug.Log("Swiftness Player : " + swiftness_enemy);
                    //Debug.Log("Offset Modifier : " + offsetModifier);
                    //Debug.Log("Distance : " + distance);
                    //Debug.Log("Max Offset Enemy : " + maxOffset);

                    float randomX = Random.Range(-maxOffset, maxOffset);
                    float randomY = Random.Range(-maxOffset, maxOffset);
                    float randomZ = Random.Range(-maxOffset, maxOffset);

                    // Cr�ation d'un vecteur 3 avec l'offset al�atoire
                    Vector3 offset = new Vector3(randomX, randomY, randomZ);

                    //Debug.Log("Enemy Offset Final : " + offset);
                    //Debug.Log("Enemy Position Final : " + _aimCursor.position);
                    cannon.Fire(_aimCursor.position + offset);

                    // Utilisation d'une munition
                    boat_stats.UseAmmo();

                }
            }
        }

        #region Animations

        public IEnumerator ShootCoroutine(Transform _aimCursor)
        {
            //BoatStats boat_stats = boat.Stats;
            BoatStats boat_stats = boatStats;
            float swiftness_enemy = FightManager.Instance.GetEnemyBoatStats(boat_stats).Swiftness;

            foreach (var cannon in cannons)
            {
                if (cannon.gameObject.activeSelf && cannon.IsLoaded)
                {
                    //Debug.Log("j'ai encore = " + fire.ShipStatScriptable.CurrentAmmos);
                    //Debug.Log("j\'utilise max = " + fire.ShipStatScriptable.MaxFireAmmos);
                    //Debug.Log("je stock = " + fire.ShipStatScriptable.AmmunitionStorage);

                    // Calcul de la distance entre le canon et la cible
                    float distance = Vector3.Distance(cannon.CannonHole.position, _aimCursor.position);

                    // Calcul de l'offset maximal en fonction de la distance et de la pr�cision
                    // Si Accuracy = 1.0 => (1 - Accuracy) = 0 => pas d'offset
                    // Si Accuracy = 0.5 => (1 - 0.5) = 0.5 => offset plus important
                    float maxOffset = distance * ((1f - boat_stats.Accuracy) + swiftness_enemy)  * offsetModifier;

                    float randomX = Random.Range(-maxOffset, maxOffset);
                    float randomY = Random.Range(-maxOffset, maxOffset);
                    float randomZ = Random.Range(-maxOffset, maxOffset);

                    // Cr�ation d'un vecteur 3 avec l'offset al�atoire
                    Vector3 offset = new Vector3(randomX, randomY, randomZ);

                    //Debug.Log("Offset Final : " + offset);
                    //Debug.Log("Position Final : " + _aimCursor.position);
                    cannon.Fire(_aimCursor.position + offset);

                    // Utilisation d'une munition
                    boat_stats.UseAmmo();

                    // Attendre avant de recommencer la boucle
                    yield return new WaitForSeconds(boat_stats.FireRate);
                }
            }

            yield return new WaitForSeconds(timerAfterShoot);

            FinalizeTask();
        }

        #endregion

        #endregion

        #endregion
    }
}
