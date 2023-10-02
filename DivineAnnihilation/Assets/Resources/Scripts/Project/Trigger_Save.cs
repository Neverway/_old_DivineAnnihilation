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

public class Trigger_Save : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private System_SaveManager saveManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        saveManager = FindObjectOfType<System_SaveManager>();
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    public void SaveGameData()
    {
        saveManager = FindObjectOfType<System_SaveManager>();
        var targetEntity = GetComponent<Trigger_Interactable>().targetEntity;
        if (targetEntity) targetEntity.currentHealth = targetEntity.stats.maxHealth;
        saveManager.SaveGameData();
    }
    public void LoadFile()
    {
        saveManager = FindObjectOfType<System_SaveManager>();
        saveManager.CheckForSaveFile();
    }
    public void EraseFile()
    {
        saveManager = FindObjectOfType<System_SaveManager>();
        saveManager.EraseGameData();
    }
}

