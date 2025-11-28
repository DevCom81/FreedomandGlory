using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Narration
{
    [CreateAssetMenu(fileName = "NarrationData", menuName = "Pillow/Narration/NarrationData", order = 0)]
    public class SO_NarrationData : ScriptableObject
    {
        public string CurrentSceneID = null;
        public string CurrentPassageID = null;
        public SerializableDictionary<string, string> Choices;
        public SO_BattleResult BattleResult;

        public void ResetChoices()
        {
            Choices.Clear();
        }
    }
}
