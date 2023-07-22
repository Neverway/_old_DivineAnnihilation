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

public class Menu_Inventory : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool menuIsOpen;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Menu menu;
    private Input_Actions.Player2DActions action;
    private System_MenuManager menuManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public void Awake()
    {
        menu = GetComponent<UI_Menu>();
        action = new Input_Actions().Player2D;
        action.Enable();
    }
    
    private void Update()
    {
        if (!menuManager) menuManager = FindObjectOfType<System_MenuManager>();
        if (!menuManager) return;
        if (action.Action2.WasPressedThisFrame())
        {
            print("test");
            if (!menuIsOpen && !menuManager.menuOpen) menu.OpenMenu();
            if (menuIsOpen) menu.CloseMenu();
            menuIsOpen = !menuIsOpen;
        }
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

