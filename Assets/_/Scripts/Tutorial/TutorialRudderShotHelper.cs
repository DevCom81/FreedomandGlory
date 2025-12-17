using System.Diagnostics;
using UnityEngine;

public class TutorialRudderShotHelper : MonoBehaviour
{
    [Header("Enemy cannon that will fire")]
    [SerializeField] private Cannon enemyCannon;

    [Header("Optional delay")]
    [SerializeField] private float delay = 0.25f;

    public void FireEnemyProofShot()
    {

        Invoke(nameof(FireNow), delay);
    }

    private void FireNow()
    {
        enemyCannon.Fire();
    }
}
