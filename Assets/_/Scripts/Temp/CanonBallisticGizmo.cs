using UnityEngine;

namespace Fight
{
    public class CanonBallisticGizmo : MonoBehaviour
    {
        [field:SerializeField] public TaskCanonComponent TaskCanon { get; private set; }
        [field:SerializeField] public float TimeStep { get; private set; } = 0.1f;
        [field:SerializeField] public float MaxTime { get; private set; } = 5;

        private void OnDrawGizmos()
        {
            if (!TaskCanon || !TaskCanon.SystemGameManager)
            {
                return;
            }
            
            float t = 0;
            Gizmos.color = Color.magenta;
            while (t < MaxTime)
            {
                Vector3 pos = FightUtils.GetParablePosition(t, 
                    TaskCanon.ShootingPoint.position, 
                    TaskCanon.ShootingPoint.forward, 
                    TaskCanon.ShootingSpeed);
                Gizmos.DrawSphere(pos, 0.1f);
                t += TimeStep;
            }
        }
    }
}
