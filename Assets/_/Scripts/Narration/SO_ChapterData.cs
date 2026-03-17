using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Narration
{
    [CreateAssetMenu(fileName = "ChapterData", menuName = "Pillow/Narration/ChapterData", order = 1)]
    public class SO_ChapterData : ScriptableObject
    {
        public SerializableDictionary<string, SerializableDictionary<int, TextAsset>> Scenes;
        [field: SerializeField] public SerializableDictionary<string, SO_Character> Characters = new SerializableDictionary<string, SO_Character>();
        [field: SerializeField] public SerializableDictionary<string, Sprite> Backgrounds = new SerializableDictionary<string, Sprite>();
    } 
}
