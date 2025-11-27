using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MyNameSpace
{
    public class javiewspawnerg : MonoBehaviour
    {
        [SerializeField] private GameObject objectToSpawn;
        [SerializeField] private float cooldownTime = 2f;
        [SerializeField] private float radius = 5f;

        private int counter = 0;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= cooldownTime)
            {
                SpawnObject();
                timer = 0f;
            }
        }

        private void SpawnObject()
        {
            counter++;
            Vector3 offset = UnityEngine.Random.insideUnitSphere * radius;
            Quaternion rotation = Quaternion.Euler(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
            Instantiate(objectToSpawn, transform.position + offset, rotation);
        }

        private void OnGUI()
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 25;
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(10, 10, 400, 50), "jaview : " + counter, style);
        }
    }
}
