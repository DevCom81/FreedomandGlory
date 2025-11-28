using UnityEngine;
using UnityEngine.EventSystems;

public class SelectableCharacter : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        // Notify the SelectionAIManager of the selected character
        SelectionAIManager.Instance.SelectCharacter(GetComponent<AIController>());
    }
}
