using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Narration
{
    [CreateAssetMenu(fileName = "Character", menuName = "Pillow/Narration/Character", order = 2)]
    public class SO_Character : ScriptableObject
    {
        public string characterName;
        public List<Sprite> characterSprites = new List<Sprite>();
    }
}
