using Boat.Equipment;
using Boat.Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.Data
{
    [Serializable]
    public class SailData
    {
        [Range(0f,1f)] public float deployment = 1f;
    }

    public enum EMastRef
    {
        NONE,
        BOW,
        MAIN_DECK,
        STERN
    }

    [Serializable] 
    public class MastData : IEditor
    {

        [Header("Settings")]
        public bool available = true;
        public EMastRef reference = EMastRef.NONE;

        [Header("Damage Level")]
        public int levelDamage = 0;
        public int maxLevelDamage = 3;

        [Header("Sails")]
        public int maxSailsNumber = 2;
        public List<SailData> sailDatas = new List<SailData>();

        // The sails of a single Mat have the same deployment
        public void SetSailsDeployment(float _deployment)
        {
            foreach (SailData data in sailDatas) { data.deployment = _deployment; }
        }

        public float GetSailsDeployment()
        {
            float somme = 0f; 
            foreach (SailData data in sailDatas)
            {
                somme += data.deployment;
            }
            return somme / sailDatas.Count;
        }


        public MastData Assign()
        {
            available = false;
            return this;
        }

        
        public void OnValidate()
        {
            if(reference == EMastRef.NONE)
            {
                Debug.LogError("Mast Reference cannot be NONE");
            }
            if(sailDatas.Count > maxSailsNumber)
            {
                maxSailsNumber = sailDatas.Count;
            }

            if (levelDamage > maxLevelDamage)
            {
                levelDamage = maxLevelDamage;
            }

            if(levelDamage < 0)
            {
                levelDamage = 0;
            }
        }

    }

    [Serializable]
    public class CannonData
    {
        public bool isReloaded = false;
    }

    [Serializable]
    public class CannonBallData
    {
        public float damage = 10f;
    }

    [Serializable]
    public class BoatPartsData : IEditor
    {
        [Header("Masts")]
        public int maxMastsNumber = 3;
        public List<MastData> masts = new List<MastData>();

        [Header("Cannons")]
        public int maxCannonsNumber = 3;
        public List<CannonData> cannons = new List<CannonData>();




        public float GetAverageDeploymentSails()
        {
            float somme = 0f;
            foreach(MastData mast in masts)
            {
                somme += mast.GetSailsDeployment();
            }
            return somme / masts.Count;
        }

        public MastData GetAvailableMastData()
        {
            foreach(MastData mast in masts)
            {
                if (mast.available) return mast.Assign();
            }
            return null;
        }

        public MastData GetMastDataByReference(EMastRef _refMast)
        {
            foreach (MastData mast in masts)
            {
                if (mast.reference == _refMast) return mast;
            }
            return null;
        }

        public void OnValidate()
        {
            // MASTS
            if (masts.Count > maxMastsNumber)
            {
                maxMastsNumber = masts.Count;
            }

            foreach (MastData mast in masts)
                mast.OnValidate(); 

            // CANNONS

            if (cannons.Count > maxCannonsNumber)
            {
                maxCannonsNumber = cannons.Count;
            }
        }
        
    }
}
