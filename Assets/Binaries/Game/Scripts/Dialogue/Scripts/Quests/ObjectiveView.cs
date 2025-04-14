using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Quests
{
    public class ObjectiveView : MonoBehaviour
    {
        [SerializeField] TMP_Text text;
        [SerializeField] Image checkmark;

        public TMP_Text Text { get => text; set => text = value; }
        public Image Checkmark { get => checkmark; set => checkmark = value; }
    }
}
