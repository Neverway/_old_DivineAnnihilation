//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UI_Inventory_Manager : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool active;
    public Inventory inventory;
    [SerializeField] private UnityEvent OnCloseMenu;
    [SerializeField] private Vector3[] equipIndicatorPositions;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Menu_Pausing menuPausing;
    public System_MenuManager menuManager;
    private System_ItemPickups itemPickups;
    [SerializeField] private Image[] itemImageTargets;
    [SerializeField] private TMP_Text[] itemTextTargets;
    [SerializeField] private Image[] equipIndicators;
    [SerializeField] private UI_ScrollControl_Text itemScrollControl;
    [SerializeField] private UI_ScrollControl_Text equipmentScrollControl;
    [SerializeField] private Sprite equipIndicatorUtility;
    [SerializeField] private Sprite equipIndicatorWeapon;
    [SerializeField] private Sprite equipIndicatorMagic;
    [SerializeField] private Sprite equipIndicatorDefense;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    menuPausing = GetComponent<Menu_Pausing>();
	    menuManager = FindObjectOfType<System_MenuManager>();
	    itemPickups = FindObjectOfType<System_ItemPickups>();
    }

    private void Update()
    {
	    if (!menuManager) menuManager = FindObjectOfType<System_MenuManager>(); // This fixes lost reference, resulting in menus getting stuck open
	    menuPausing.active = active;
	    ToggleMenuInput();
	    if (!active) return;
	    UpdateInventory();
	    UpdateEquipIndicators();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void ToggleMenuInput()
    {
	    if (Input.GetButtonDown("Select") && !menuManager.menuOpen)
	    {
		    active = true;
		    transform.GetChild(0).gameObject.SetActive(true);
	    }
	    else if (Input.GetButtonDown("Select") && active)
	    {
		    active = false;
		    transform.GetComponentInChildren<UI_Inventory_ActionMenu>().CloseActionMenu();
		    transform.GetChild(0).gameObject.SetActive(false);
		    OnCloseMenu.Invoke();
	    }
    }

    private int GetNextOpenSlot(string _itemGroup)
    {
	    for (int i = 0; i < 5; i++)
	    {
		    if (_itemGroup == "Item" && inventory.items[i].name == "---") return i;
		    if (_itemGroup == "Equipment" && inventory.equipment[i].name == "---") return i;
	    }
	    return -1;
    }

    private void UpdateInventory()
    {
	    for (int i = 0; i < inventory.items.Length; i++)
	    {
		    itemImageTargets[i].sprite = inventory.items[i].icon;
		    itemImageTargets[i+5].sprite = inventory.equipment[i].icon;
		    
		    // Setting the name twice since the first one covers if the menu is disabled (This sucks, but I'm tired)
		    itemTextTargets[i].text = inventory.items[i].name;
		    itemTextTargets[i+5].text = inventory.equipment[i].name;
		    
		    itemScrollControl.SetNormalText(i, inventory.items[i].name);
		    itemScrollControl.SetSelectedText(i, inventory.items[i].name);
		    equipmentScrollControl.SetNormalText(i, inventory.equipment[i].name);
		    equipmentScrollControl.SetSelectedText(i, inventory.equipment[i].name);
	    }
    }

    private void UpdateEquipIndicators()
    {
	    for (int i = 0; i < equipIndicators.Length; i++)
	    {
		    equipIndicators[i].enabled = false;
	    }
	    if (inventory.equippedUtility == 0) equipIndicators[10].enabled = true;
	    else
	    {
		    equipIndicators[inventory.equippedUtility - 1].sprite = equipIndicatorUtility;
		    equipIndicators[inventory.equippedUtility - 1].enabled = true;
	    }

	    if (inventory.equippedWeapon == 0) equipIndicators[11].enabled = true;
	    else
	    {
		    equipIndicators[inventory.equippedWeapon - 1].sprite = equipIndicatorWeapon;
		    equipIndicators[inventory.equippedWeapon - 1].enabled = true;
	    }

	    if (inventory.equippedMagic == 0) equipIndicators[12].enabled = true;
	    else
	    {
		    equipIndicators[inventory.equippedMagic - 1].sprite = equipIndicatorMagic;
		    equipIndicators[inventory.equippedMagic - 1].enabled = true;
	    }

	    if (inventory.equippedDefence == 0) equipIndicators[13].enabled = true;
	    else
	    {
		    equipIndicators[inventory.equippedDefence - 1].sprite = equipIndicatorDefense;
		    equipIndicators[inventory.equippedDefence - 1].enabled = true;
	    }
    }

    public void UnequipIfEquipped(int _itemSlot)
    {
	    print(_itemSlot);
	    _itemSlot++;
	    if (inventory.equippedUtility == _itemSlot) inventory.equippedUtility = 0;
	    if (inventory.equippedWeapon == _itemSlot) inventory.equippedWeapon = 0;
	    if (inventory.equippedMagic == _itemSlot) inventory.equippedMagic = 0;
	    if (inventory.equippedDefence == _itemSlot) inventory.equippedDefence = 0;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public bool CanAddItem(string _itemID)
    {
	    var group = itemPickups.GetItemGroup(_itemID);
	    var slot = GetNextOpenSlot(group);
	    if (slot == -1) return false;
	    return true;
    }
    public void RemoveItem(int _itemSlot, string _itemGroup)
    {
	    // What group should the item fall under? (item or equipment?)
	    var group = _itemGroup;
	    
	    // Assign icon to that slot
	    if (group == "Item") inventory.items[_itemSlot].icon = itemPickups.blankIcon;
	    if (group == "Equipment") inventory.equipment[_itemSlot].icon = itemPickups.blankIcon;
	    
	    // Assign name to that slot
	    if (group == "Item") inventory.items[_itemSlot].name = "---";
	    if (group == "Equipment") inventory.equipment[_itemSlot].name = "---";
	    
	    // Assign description to that slot
	    if (group == "Item") inventory.items[_itemSlot].description = "";
	    if (group == "Equipment") inventory.equipment[_itemSlot].description = "";
	    
	    // Assign description to that slot
	    if (group == "Item") inventory.items[_itemSlot].discardable = false;
	    if (group == "Equipment") inventory.equipment[_itemSlot].discardable = false;
	    
	    if (group == "Item") UnequipIfEquipped(_itemSlot);
	    if (group == "Equipment") UnequipIfEquipped(_itemSlot+5);
	    
    }
    
    public void AddItem(string _itemID)
    {
	    // What group should the item fall under? (item or equipment?)
	    var group = itemPickups.GetItemGroup(_itemID);
	    // What's the next empty slot
	    var slot = GetNextOpenSlot(group);
	    if (slot == -1) return;
	    
	    // Assign icon to that slot
	    if (group == "Item") inventory.items[slot].icon = itemPickups.GetItemIcon(_itemID);
	    if (group == "Equipment") inventory.equipment[slot].icon = itemPickups.GetItemIcon(_itemID);
	    
	    // Assign name to that slot
	    if (group == "Item") inventory.items[slot].name = _itemID;
	    if (group == "Equipment") inventory.equipment[slot].name = _itemID;
	    
	    // Assign description to that slot
	    if (group == "Item") inventory.items[slot].description = itemPickups.GetItemDescription(_itemID);
	    if (group == "Equipment") inventory.equipment[slot].description = itemPickups.GetItemDescription(_itemID);
	    
	    // Assign discardable to that slot
	    if (group == "Item") inventory.items[slot].discardable = itemPickups.GetItemDiscardable(_itemID);
	    if (group == "Equipment") inventory.equipment[slot].discardable = itemPickups.GetItemDiscardable(_itemID);
	    
	    // Assign item class to that slot
	    if (group == "Item") inventory.items[slot].itemClass = itemPickups.GetItemClass(_itemID);
	    if (group == "Equipment") inventory.equipment[slot].itemClass = itemPickups.GetItemClass(_itemID);
    }

    public string GetEquippedWeapon()
    {
	    if (inventory.equippedWeapon == 0) return "";
	    if (inventory.equippedWeapon > 5) return inventory.equipment[inventory.equippedWeapon-6].name;
	    return inventory.equipment[inventory.equippedWeapon].name;
    }

    [Serializable]
    public class Inventory
    {
	    [Range(0,10)]public int equippedUtility;
        [Range(0,10)]public int equippedWeapon;
        [Range(0,10)]public int equippedMagic;
        [Range(0,10)]public int equippedDefence;
	    public Slot[] items;
	    public Slot[] equipment;
    }

    [Serializable]
    public class Slot
    {
	    public string name;
	    public Sprite icon;
	    public string description;
	    public bool discardable;
	    public string group;
	    public string itemClass;
    }
}

