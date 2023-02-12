//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Controls_Manager : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool active;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Menu_Pausing menuPausing;
    public System_MenuManager menuManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    menuPausing = GetComponent<Menu_Pausing>();
	    menuManager = FindObjectOfType<System_MenuManager>();
    }

    private void Update()
    {
	    if (!menuManager) menuManager = FindObjectOfType<System_MenuManager>(); // This fixes lost reference, resulting in menus getting stuck open
	    menuPausing.active = active;
	    ToggleMenuInput();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void ToggleMenuInput()
    {
	    if (Input.GetButtonDown("Start") && !menuManager.menuOpen)
	    {
		    active = true;
		    transform.GetChild(0).gameObject.SetActive(true);
	    }
	    else if (Input.GetButtonDown("Start") && active || Input.GetButtonDown("Interact") && active )
	    {
		    active = false;
		    transform.GetChild(0).gameObject.SetActive(false);
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

