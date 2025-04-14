// CREDITS TO https://gist.github.com/h1ddengames/5a78674391e5b50dad8cdd638a46b706

using System.Collections;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Dropdown))]
[DisallowMultipleComponent]
public class DropDownController : MonoBehaviour, IPointerClickHandler {
    [Tooltip("Indexes that should be ignored. Indexes are 0 based.")]
    public List<int> indexesToDisable = new List<int>();

    private TMP_Dropdown dropdown;

    public TMP_Dropdown Dropdown { get => dropdown; set => dropdown = value; }

    private void Awake() {
        Dropdown = GetComponent<TMP_Dropdown>();
    }

    public void OnPointerClick(PointerEventData _eventData) {
        var dropDownList = GetComponentInChildren<Canvas>();
        if(!dropDownList) return;

        // If the dropdown was opened find the options toggles
        var toogles = dropDownList.GetComponentsInChildren<Toggle>(true);

        for(var i = 0; i < toogles.Length; i++) {
            toogles[i].interactable = !indexesToDisable.Contains(i - 1);
        }
    }

    // Anytime change a value by index
    public void EnableOption(int _index, bool _enable) {
        if(_enable) {
            // remove index from disabled list
            if(indexesToDisable.Contains(_index)) {
                indexesToDisable.Remove(_index);
            }
        } else {
            // add index to disabled list
            if(!indexesToDisable.Contains(_index)) {
                indexesToDisable.Add(_index);
            }
        }

        var dropDownList = GetComponentInChildren<Canvas>();

        // If this returns null than the Dropdown was closed
        if(!dropDownList) return;

        // If the dropdown was opened find the options toggles
        var toogles = dropDownList.GetComponentsInChildren<Toggle>(true);
        toogles[_index].interactable = _enable;
    }

    // Anytime change a value by string label
    public void EnableOption(string _label, bool _enable) {
        if (!Dropdown) return;
        
        var index = Dropdown.options.FindIndex(o => string.Equals(o.text, _label));

        // We need a 1-based index
        EnableOption(index/* + 1*/, _enable);
    }
}
