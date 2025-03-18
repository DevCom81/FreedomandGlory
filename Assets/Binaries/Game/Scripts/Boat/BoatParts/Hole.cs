using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Boat.Parts
{
    public class Hole : MonoBehaviour
    {
        [SerializeField] private Sprite[] holeSprites;
        [SerializeField] private Image holeImage;



        public void SwitchSprite(int _index)
        {
            if(_index >= holeSprites.Length)
            {
                _index = holeSprites.Length - 1;
                Debug.LogWarning("Index isn't valid!");
            }

            if(_index < 0)
            {
                _index = 0;
                Debug.LogWarning("Index isn't valid!");
            }

            holeImage.sprite = holeSprites[_index];
        }
        
    }
}
