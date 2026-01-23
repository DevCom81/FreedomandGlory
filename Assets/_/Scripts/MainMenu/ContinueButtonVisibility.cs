using SaveSystem;
using UnityEngine;

namespace MainMenu
{
    public sealed class ContinueButtonVisibility : MonoBehaviour
    {
        private string saveFileName = null;

        private void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            bool hasSave = SaveManager.Instance != null && SaveManager.Instance.SaveExists(saveFileName);
            gameObject.SetActive(hasSave);
        }
    }
}