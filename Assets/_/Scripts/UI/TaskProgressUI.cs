using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskProgressUI : MonoBehaviour
{
    [field: SerializeField] public TMP_Text TaskNameText { get; private set; }
    [field: SerializeField] public Slider TaskProgressSlider { get; private set; }
}
