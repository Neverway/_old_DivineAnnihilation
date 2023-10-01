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
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Trigger_Interactable))]
public class Trigger_PickupGold : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public int amount;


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
    public void activate()
    {
        GetComponent<Trigger_Interactable>().targetEntity.gameObject.GetComponent<Entity>().currentGold += amount;
        Destroy(gameObject);
    }
}

