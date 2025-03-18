using Tasks;
using UnityEngine;

namespace Boat.Parts
{
    public class Ropes : Part
    {
        [SerializeField] private Mast mast;
        [SerializeField] private ManipulateSailTask manipulateSailTask;

        public Mast Mast { get => mast; }

        private void OnValidate()
        {
            mast = GetComponentInParent<Mast>();
            manipulateSailTask = GetComponent<ManipulateSailTask>();


        }
        public void ChangeDeployment(float _value)
        {
        }
    }
}
