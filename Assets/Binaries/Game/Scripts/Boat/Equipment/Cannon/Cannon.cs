using Attributes;
using UnityEngine;

namespace Boat.Equipment
{
    public class Cannon : MonoBehaviour
    {
        #region Fields

        [SerializeField] private CannonBall prefabCannonBall; // TODO : faire en sorte que le boulet que le joueur porte entre dans le canon (si on a diff�rent boulet, la prefab n'aura aucun sens)
        [SerializeField] private CannonBall ball;
        [SerializeField] private Transform cannonHole;
        [SerializeField] private bool isLoaded = false;

        [SerializeField] private Vector3 target;

        #endregion

        #region Properties

        public bool IsLoaded { get { return isLoaded; } set { isLoaded = value; } }

        public Transform CannonHole { get { return cannonHole; } }

        #endregion

        #region Methods

        [Button("FIRE")]
        public void Fire()
        {
            if (isLoaded)
            {
                CannonBall new_cannon_ball = Instantiate(prefabCannonBall,
                cannonHole.position,
                Quaternion.LookRotation(target - cannonHole.position));
                new_cannon_ball.target = target;
                isLoaded = false;
            }
        }
        public void Fire(Vector3 _target)
        {
            if (isLoaded)
            {
                CannonBall new_cannon_ball = Instantiate(ball ? ball : prefabCannonBall,
                 cannonHole.position,
                 Quaternion.LookRotation(_target - cannonHole.position));
                 new_cannon_ball.target = _target;
                new_cannon_ball.Fire();
                ball = null;
                isLoaded = false;
            }
        }

        // A Utiliser plus tard
        public void Reload(CannonBall _ball)
        {
            if (!isLoaded)
            {
                ball = _ball;
                isLoaded = true;
            }
            else
            {
                //Debug.Log("Already loaded");
            }
        }

        public void Reload()
        {
            if (!isLoaded)
            {
                isLoaded = true;
            }
            else
            {
                //Debug.Log("Already loaded");
            }
        }

        #endregion
    }
}
