//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: 
// Purpose: 
// Applied to: 
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Trigger_DataFlag : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("A unique ID used to identify this data flag in the save file")]
    public int uniqueID;
    [Tooltip("This is just an unused string where you can type the purpose of this data flag")]
    public string purpose;
    [Tooltip("The current/starting value of the data flag")]
    public int intDataFlag;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private List<UnityEvent> OnIntReturnValue;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    public void SetDataFlag(int _value)
    {
        intDataFlag = _value;
    }
    
    public void ExecuteFlagEvent()
    {
        if (OnIntReturnValue[intDataFlag] != null) OnIntReturnValue[intDataFlag].Invoke();
    }
}

