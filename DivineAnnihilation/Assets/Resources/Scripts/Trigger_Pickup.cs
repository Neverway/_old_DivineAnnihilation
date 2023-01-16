//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Trigger_Pickup : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    private bool inTrigger; // Is true if the player is in the trigger
    public string itemID;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Inventory_Manager inventoryManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    inventoryManager = FindObjectOfType<UI_Inventory_Manager>();
    }

    private void Update()
    {
	    if (!inTrigger) return;
	    if (Input.GetButtonDown("Interact") && inventoryManager.CanAddItem(itemID))
	    {
		    inventoryManager.AddItem(itemID);
		    Destroy(gameObject.transform.parent.gameObject);
	    }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (!other.CompareTag("Ent_Player")) return;
	    inTrigger = true;
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
	    if (!other.CompareTag("Ent_Player")) return;
	    inTrigger = false;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

