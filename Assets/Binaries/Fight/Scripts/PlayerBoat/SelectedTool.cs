using UnityEngine;
using UnityEngine.UI;
using Managers;


namespace Tools
{
    public class SelectedTool : MonoBehaviour
    {
        #region Champs
        //INSPECTOR

        //PRIVATES
        Camera _camera;
        LayerMask _tool;
        UnitSelectionManager _unitSelectionManager;
        CoroutinesStates _coroutinesStates;

	    //PUBLICS
  
        #endregion
        #region Default Informations

        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            _camera = Camera.main;
            _unitSelectionManager = GetComponentInParent<UnitSelectionManager>();
        }

        // Update is called once per frame
        void Update()
        {
            SelectTool();
        }
        #endregion
        #region Methods
        void SelectTool()
        {
            if (_unitSelectionManager.UnitsSelected.Count > 0)
            {
                RaycastHit hit;
                Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, _tool))
                {
                    var image = hit.collider.gameObject.GetComponentInChildren<Image>();
                    if (image != null)
                    {
                        //StartCoroutine(_coroutinesStates.BlinkImage(image, 1f));
                    }

                }
            } 
        }

        public void SetImageAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
        #endregion
        #region Coroutines
        #endregion
    }
}