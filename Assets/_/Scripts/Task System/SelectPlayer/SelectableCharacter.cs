using UnityEngine;

public class SelectableCharacter : MonoBehaviour
{
    private void OnMouseDown()
    {
        // Notify the SelectionAIManager of the selected character
        SelectionAIManager.Instance.SelectCharacter(GetComponent<AIController>());
    }
}
