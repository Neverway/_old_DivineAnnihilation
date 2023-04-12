//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Add an item to an entities inventory when the activate this trigger
// Applied to: Pickup trigger
// Editor script: 
// Notes: Right now, only the player can pickup items
//
//=============================================================================

using UnityEngine;

public class Trigger_Pickup : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public string itemID;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool inTrigger;
    
    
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
	    Pickup();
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
    private void Pickup()
    {
	    if (Input.GetButtonDown("Interact") && inventoryManager.CanAddItem(itemID))
	    {
		    inventoryManager.AddItem(itemID);
		    Destroy(gameObject);
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

