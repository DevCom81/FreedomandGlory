using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Quests
{
    public class ObjectiveView : MonoBehaviour
    {
        [SerializeField] TMP_Text _text;
        [SerializeField] Image _checkmark;

        public TMP_Text Text { get => _text; set => _text = value; }
        public Image Checkmark { get => _checkmark; set => _checkmark = value; }
    }
}
