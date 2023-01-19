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
using UnityEngine.Events;

public class UI_Inventory_ActionMenu : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Vector3[] actionMenuPositions;
    [SerializeField] private UnityEvent OnOpenMenu;
    [SerializeField] private UnityEvent OnCloseMenu;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private int selectedSlot;
    public Textbox_Data textboxData;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Inventory_Manager inventoryManager;
    private UI_Textbox_Manager textboxManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    inventoryManager = FindObjectOfType<UI_Inventory_Manager>();
	    textboxManager = FindObjectOfType<UI_Textbox_Manager>();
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
    public void OpenActionMenu(int _currentSelectedSlot)
    {
	    selectedSlot = _currentSelectedSlot;
	    if (selectedSlot < 5 && inventoryManager.inventory.items[selectedSlot].name == "---") return;
	    if (selectedSlot > 4 && inventoryManager.inventory.equipment[selectedSlot-5].name == "---") return;
	    
	    gameObject.transform.GetChild(0).gameObject.transform.localPosition = actionMenuPositions[selectedSlot];
	    gameObject.transform.GetChild(0).gameObject.SetActive(true);
	    OnOpenMenu.Invoke();
    }
    
    public void CloseActionMenu()
    {
	    gameObject.transform.GetChild(0).gameObject.SetActive(false);
	    OnCloseMenu.Invoke();
    }
    
    public void ActionEquip()
    {
	    if (selectedSlot < 5)
	    {
		    if (inventoryManager.inventory.items[selectedSlot].itemClass is "Equipment" or "Consumable" )
		    {
			    if (inventoryManager.inventory.equippedUtility == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedUtility = selectedSlot+1;
		    }
		    if (inventoryManager.inventory.items[selectedSlot].itemClass is "Bladed" or "Bludgeoning" or "Pole-Arm" or "Ranged")
		    {
			    if (inventoryManager.inventory.equippedWeapon == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedWeapon = selectedSlot+1;
		    }
		    if (inventoryManager.inventory.items[selectedSlot].itemClass == "Magic")
		    {
			    if (inventoryManager.inventory.equippedMagic == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedMagic = selectedSlot+1;
		    }
		    if (inventoryManager.inventory.items[selectedSlot].itemClass is "Defense")
		    {
			    if (inventoryManager.inventory.equippedDefence == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedDefence = selectedSlot+1;
		    }
	    }
	    if (selectedSlot > 4)
	    {
		    if (inventoryManager.inventory.equipment[selectedSlot-5].itemClass is "Equipment" or "Consumable" )
		    {
			    if (inventoryManager.inventory.equippedUtility == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedUtility = selectedSlot+1;
		    }
		    if (inventoryManager.inventory.equipment[selectedSlot-5].itemClass is "Bladed" or "Bludgeoning" or "Pole-Arm" or "Ranged")
		    {
			    if (inventoryManager.inventory.equippedWeapon == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedWeapon = selectedSlot+1;
		    }
		    if (inventoryManager.inventory.equipment[selectedSlot-5].itemClass == "Magic")
		    {
			    if (inventoryManager.inventory.equippedMagic == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedMagic = selectedSlot+1;
		    }
		    if (inventoryManager.inventory.equipment[selectedSlot-5].itemClass is "Defense")
		    {
			    if (inventoryManager.inventory.equippedDefence == selectedSlot+1) inventoryManager.UnequipIfEquipped(selectedSlot);
			    else inventoryManager.inventory.equippedDefence = selectedSlot+1;
		    }
	    }
    }
    
    public void ActionInspect()
    {
	    print(textboxData.textboxLines[0].textContent);
	    print(inventoryManager.inventory.items[selectedSlot].description);
	    if (selectedSlot < 5) textboxData.textboxLines[0].textContent = inventoryManager.inventory.items[selectedSlot].description;
	    else if (selectedSlot > 4) textboxData.textboxLines[0].textContent = inventoryManager.inventory.equipment[selectedSlot-5].description;
	    textboxManager.textboxData = textboxData;
	    textboxManager.StartTextbox();
    }
    
    public void ActionSwap()
    {
    }
    
    public void ActionDiscard()
    {
	    if (selectedSlot < 5 && inventoryManager.inventory.items[selectedSlot].discardable)
	    {
		    inventoryManager.RemoveItem(selectedSlot, "Item");
	    }
	    else if (selectedSlot > 4 && inventoryManager.inventory.equipment[selectedSlot-5].discardable)
	    {
		    inventoryManager.RemoveItem(selectedSlot-5, "Equipment");
	    }
	    CloseActionMenu();
    }

    public void SetSelectedSlot(int _selectedSlot)
    {
	    selectedSlot = _selectedSlot;
    }
}

