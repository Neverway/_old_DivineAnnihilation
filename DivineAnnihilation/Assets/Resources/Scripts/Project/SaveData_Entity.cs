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

[RequireComponent(typeof(Entity))]
public class SaveData_Entity : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("A unique ID used to identify this data entity in the save file")]
    public int uniqueID;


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
    private void OnEnable()    { GetComponent<Entity>().EntityDeath += OnEntityDeath; }
    private void OnDisable() { GetComponent<Entity>().EntityDeath -= OnEntityDeath; }
    
    private void OnEntityDeath()
    {
        FindObjectOfType<System_SaveManager>().ReportEntityDeath(uniqueID);
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

