using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSFX : MonoBehaviour
{
    [Header("SFX")]
    [SerializeField] private AudioClip footstepSFX;
    [SerializeField][Range(0, 1)] private float footstepSFXVolume;
    private AudioSource footstepSource;

    [SerializeField] private AudioClip repairSFX;
    [SerializeField][Range(0, 1)] private float repairSFXVolume;
    [SerializeField] private float repairSFXDelay;

    [SerializeField] private List<AudioClip> yarrrrSFXs;
    [SerializeField][Range(0, 1)] private float yarrrrSFXVolume;

    public void PlayActionSFX(ObjectAction action)
    {
        switch (action)
        {
            case ObjectAction.PickCannonball:
            case ObjectAction.PickPlank:
            case ObjectAction.PickWater:
            case ObjectAction.LoadCannon:
                break;
            case ObjectAction.RepairShip:
                PlayRepairSFX();
                break;
            case ObjectAction.ExtinguishFire:
            default:
                break;
        }
    }

    public void PlayFootstepSFX()
    {
        StopFootstepSFX();

        if (footstepSFX)
        {
            footstepSource = SFXManager.Instance.PlaySFX(footstepSFX, transform, footstepSFXVolume);
            footstepSource.loop = true;
        }
    }

    public void StopFootstepSFX()
    {
        if (footstepSource)
        {
            footstepSource.loop = false;
            footstepSource.Stop();
            footstepSource = null;
        }
    }

    public void PlayRepairSFX()
    {
        if (repairSFX)
            SFXManager.Instance.PlaySFXDelayed(repairSFX, transform,  repairSFXDelay, repairSFXVolume);
    }

    public void PlayYarrrrSFX()
    {
        if (yarrrrSFXs.Count > 0)
            SFXManager.Instance.PlayRandomSFX(yarrrrSFXs, transform, yarrrrSFXVolume);
    }
}
