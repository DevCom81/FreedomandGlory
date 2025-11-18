using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    void Update()
    {
        Transform camTransform = Camera.main.transform;
        transform.LookAt(transform.position + camTransform.rotation * Vector3.back, camTransform.rotation * Vector3.up);
    }
}
