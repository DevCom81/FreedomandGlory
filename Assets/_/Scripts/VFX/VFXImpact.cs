using System;
using NaughtyAttributes;
using UnityEngine;

public class VFXImpact : MonoBehaviour
{
    public ParticleSystem[] Emitters;

    [Button] public void PlayVFX()
    {
        foreach (var emitter in Emitters)
        {
            emitter.Play();
        }
    }

    public void StopVFX()
    {
        foreach (var emitter in Emitters)
        {
            emitter.Stop();
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, .0f, 0.0f, .5f);
        Gizmos.DrawCube(Vector3.zero + transform.position, new Vector3(2.5f, .1f, 2.5f));
    }
}
