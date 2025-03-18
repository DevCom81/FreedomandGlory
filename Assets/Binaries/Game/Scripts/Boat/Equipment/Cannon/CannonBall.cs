using Boat.Parts;
using StateMachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Events;

namespace Boat.Equipment
{
    public class CannonBall : Tool
    {
        #region Fields

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private Rigidbody rb;

        [Header("Settings")]
        public float gravity = 9.81f;
        public float heightDivider = 1.5f;
        [SerializeField] private float lifeDuration = 5f;

        [SerializeField] private float speed = 100f;
        [SerializeField] private float damage = 10f;

        [SerializeField] private LayerMask layerMask;

        private bool askToFire = false;
        public Vector3 target;
        public Vector3 targetVelocity;

        public float Damage = 10f;
        #endregion

        #region Properties


        #endregion

        #region Events

        [SerializeField] private UnityEvent OnHit = new UnityEvent();

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            rb = GetComponent<Rigidbody>();
            meshRenderer.enabled = false;
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            meshRenderer = GetComponent<MeshRenderer>();
        }

        private void Start()
        {
            if (askToFire)
            {
                meshRenderer.enabled = true;
                rb.velocity = (target - transform.position).normalized * speed;
                Destroy(gameObject, lifeDuration);
            }
        }

        private void OnCollisionEnter(Collision _collision)
        {
            bool compareLayer = _collision.gameObject.layer == layerMask;
            OnHit?.Invoke();

            if (compareLayer)
            {
                var effect = _collision.gameObject.GetComponentInChildren<ParticleSystem>();
                effect?.Play();
                var sound = _collision.gameObject.GetComponentInChildren<AudioSource>();
                sound?.Play();
                Destroy(gameObject);
            }
        }

        #endregion

        #region Calculus

        private Vector3 CalculateBallisticVelocity()
        {
            Vector3 direction = target - transform.position;
            float height = direction.y;
            direction.y = 0;
            float distance = direction.magnitude;
            float angle = 45f * Mathf.Deg2Rad;

            float velocityY = Mathf.Sin(angle) * speed;
            float velocityXZ = Mathf.Cos(angle) * speed;

            Vector3 result = direction.normalized * velocityXZ;
            result.y = velocityY;
            return result;
        }

        private Vector3 PredictTargetPosition()
        {
            Vector3 direction = target - transform.position;
            float distance = new Vector2(direction.x, direction.z).magnitude;

            float estimatedTime = distance / speed;

            return target + targetVelocity * estimatedTime;
        }

        private Vector3 CalculateVelocity()
        {
            Vector3 direction = target - transform.position;
            float distance = new Vector2(direction.x, direction.z).magnitude;
            float heightDifference = direction.y;

            float height = Mathf.Max(heightDifference, distance / heightDivider);

            float a = gravity;
            float b = -2 * speed;
            float c = 2 * height;
            float delta = b * b - 4 * a * c;

            if (delta < 0) return Vector3.zero;

            float timeToPeak = (-b - Mathf.Sqrt(delta)) / (2 * a);
            float totalTime = 2 * timeToPeak; 

            float vx = direction.x / totalTime;
            float vz = direction.z / totalTime;
            float vy = (2 * height) / timeToPeak;

            Vector3 velocity = new Vector3(vx, vy, vz).normalized * speed;
            return velocity;
        }

        #endregion

        public override void Take(CrewMemberComponent _crewMember)
        {
            SetCrewMember(_crewMember);
            Debug.Log("Take Cannon Ball");
            crewMember.playerLogo.SetObjectLogo(logoTool);
        }

        public override void Drop()
        {
            crewMember.playerLogo.DeleteObjectLogo();
            Debug.Log("Drop Cannon Ball");
        }

        public override void Use()
        {
            crewMember.playerLogo.DeleteObjectLogo();
            Debug.Log("Use Cannon Ball");
        }

        public void Fire()
        {
            if(equipmentManager) equipmentManager.BoatStats.UseAmmo();
            askToFire = true;
        }

        #endregion
    }
}
