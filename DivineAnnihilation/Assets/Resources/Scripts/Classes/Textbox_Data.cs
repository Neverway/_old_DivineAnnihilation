//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class Textbox_Data
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public TextboxLine[] textboxLines;
    [Tooltip("Fires when the textbox is closed")]
    public UnityEvent OnTextboxFinish;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    [Serializable]
    public class TextboxLine
    {
        [Tooltip("The name of the entity that's talking")]
        public string name;
        [Tooltip("The text that appears in the textbox")]
        public string textContent;
        [Tooltip("The sprites of the character that's talking")]
        public Sprite[] portraits;
        [Tooltip("Fires once the current line has finished printing")]
        public UnityEvent OnLineFinish;
    }
}

