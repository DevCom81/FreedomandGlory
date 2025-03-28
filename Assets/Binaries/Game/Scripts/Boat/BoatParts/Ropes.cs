using Tasks;
using UnityEngine;

namespace Boat.Parts
{
    public class Ropes : Part
    {
        #region Fields

        [SerializeField] private Mast mast;
        [SerializeField] private ManipulateSailTask manipulateSailTask;

        #endregion

        #region Properties

        public Mast Mast { get => mast; }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            mast = GetComponentInParent<Mast>();
            manipulateSailTask = GetComponent<ManipulateSailTask>();
        }

        private void Start()
        {
            mast = GetComponentInParent<Mast>();
            manipulateSailTask = GetComponent<ManipulateSailTask>();
        }

        #endregion

        #endregion
    }
}
