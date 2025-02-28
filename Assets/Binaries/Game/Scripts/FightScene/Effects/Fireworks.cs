using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Managers;
using Attributes;
using System.Linq;
using UnityEngine.VFX;


namespace Effects
{
    public class Fireworks : MonoBehaviour
    {
        #region Fields

        [Header("List of fireworks")]
        [SerializeField] private List<VisualEffect> fireworks = new List<VisualEffect>();

        [Header("Timer")]
        [SerializeField] private float minTimer;
        [SerializeField] private float maxTimer;

        [Header("Activation")]
        [SerializeField] private bool victory;

        private Coroutine animationCoroutine;

        #endregion

        #region Properties

        public bool Victory { get => victory; set => victory = value; }
        public float MinTimer { get => minTimer; set => minTimer = value; }
        public float MaxTimer { get => maxTimer; set => maxTimer = value; }
        public List<VisualEffect> AllFireworks { get => fireworks; set => fireworks = value; }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Start()
        {
            victory = false;

            if (fireworks.Count == 0)
            {
                PickUpFireworks();
            }
            DisableFireworks();
        }

        private void Reset()
        {
            victory = false;
            minTimer = 0.5f;
            maxTimer = 3f;
        }

        #endregion

        #region Editor Methods

        [Button("Pick Up Fireworks")]
        public void PickUpFireworks()
        {
            ClearFireworks();
            fireworks = GetComponentsInChildren<VisualEffect>().ToList();
        }

        [Button("Clear Fireworks")]
        public void ClearFireworks()
        {
            fireworks.Clear();
        }

        [Button("Disable Fireworks")]
        public void DisableFireworks()
        {
            foreach (var effect in fireworks)
            {
                effect.gameObject.SetActive(false);
            }
        }

        [Button("Enable Fireworks")]
        public void EnableFireworks()
        {
            foreach (var effect in fireworks)
            {
                effect.gameObject.SetActive(true);
            }
        }

        #endregion

        public void IsVictory(bool _victory)
        {
            victory = _victory;
            if (victory)
            {
                animationCoroutine = StartCoroutine(FireworksCoroutine());
            }
        }

        #region Animation

        private IEnumerator FireworksCoroutine()
        {
            float randomDelay = UnityEngine.Random.Range(MinTimer, MaxTimer);

            foreach (var firework in fireworks)
            {
                firework.gameObject.SetActive(true);

                float randomSet = UnityEngine.Random.Range(5f, 8f);
                yield return new WaitForSeconds(randomSet);

                firework.gameObject.SetActive(false);
            }
            yield return new WaitForSeconds(randomDelay);
        }

        #endregion

        #endregion
    }
}