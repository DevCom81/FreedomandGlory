using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Attributes
{
    public class ButtonAttribute : Attribute
    {
        public string buttonText;

        public ButtonAttribute(string buttonText)
        {
            this.buttonText = buttonText;
        }
    }
}
