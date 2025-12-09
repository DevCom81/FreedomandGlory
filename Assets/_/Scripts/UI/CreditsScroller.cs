using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollspeed = 20f;

    void Update()
    {
        transform.Translate(Vector3.up * scrollspeed * Time.deltaTime);
    }
}
