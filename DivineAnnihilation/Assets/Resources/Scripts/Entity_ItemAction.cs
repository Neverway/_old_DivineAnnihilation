//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_ItemAction : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public string equippedUtility;
    public string equippedWeapon;
    public string equippedMagic;
    public string equippedDefense;
    [Header("0=None, 1=Utility, 2=Weapon, 3=Magic")]
    [Range(0, 3)] public int activeAction = 1;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	
    }

    private void Update()
    {
	
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void ExecuteItemAction()
    {
	    switch (activeAction)
	    {
		    case 1 when equippedUtility == "":
		    case 2 when equippedWeapon == "":
		    case 3 when equippedMagic == "":
			    return;
	    }
    }
}

