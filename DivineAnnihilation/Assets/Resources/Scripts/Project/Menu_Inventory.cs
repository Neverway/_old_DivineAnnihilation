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
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Inventory : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool menuIsOpen;
    private bool initialized;
    private int selectedItemSlot;
    [SerializeField] private List<Textbox_Data> description;
    private Item storedItem;
    

    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Menu menu;
    private Input_Actions.Player2DActions action;
    private System_MenuManager menuManager;
    private List<TMP_Text> itemNames = new List<TMP_Text>();
    private List<Image> itemImages = new List<Image>();
    private List<Image> equippedItemImages = new List<Image>();
    [SerializeField] private Entity_Inventory targetEntityInventory;
    [SerializeField] private GameObject itemsContainer;
    [SerializeField] private GameObject equippedItemsContainer;
    [SerializeField] private Sprite blankItemSprite;
    [SerializeField] private UI_Menu itemInspectMenu;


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
        if (menuIsOpen)
        {
            UpdateInventory();
        }
        if (!menuManager) menuManager = FindObjectOfType<System_MenuManager>();
        if (!menuManager) return;
        if (action.Action2.WasPressedThisFrame())
        {
            if (!menuIsOpen && !menuManager.menuOpen)
            {
                menu.OpenMenu();
                menuIsOpen = true;
            }

            else if (menuIsOpen)
            {
                menu.CloseMenu();
                menuIsOpen = false;
            }
        }
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void UpdateInventory()
    {
        GetInitialReferences();
        /*for (int i = 0; i < itemImages.Count; i++)
        {
            itemImages[i].sprite = targetEntityInventory.items[i].inventoryIcon;
        }*/
        for (int i = 0; i < itemNames.Count; i++)
        {
            if (targetEntityInventory.items[i] == null) itemNames[i].text = "---";
            else itemNames[i].text = targetEntityInventory.items[i].itemName;
        }
        for (int i = 0; i < itemImages.Count; i++)
        {
            if (targetEntityInventory.items[i] == null) itemImages[i].sprite = blankItemSprite;
            else itemImages[i].sprite = targetEntityInventory.items[i].inventoryIcon;
        }
        for (int i = 0; i < equippedItemImages.Count; i++)
        {
            if (targetEntityInventory.equippedItems[i] == null) equippedItemImages[i].enabled = false;
            else
            {
                equippedItemImages[i].enabled = true; 
                equippedItemImages[i].sprite = targetEntityInventory.equippedItems[i].inventoryIcon;
            }
        }
    }

    private void GetInitialReferences()
    {
        if (initialized) return;
        foreach (TMP_Text _item in itemsContainer.GetComponentsInChildren<TMP_Text>())
        {
            itemNames.Add(_item);
        }
        foreach (UnityEngine.UI.Image _item in itemsContainer.GetComponentsInChildren<UnityEngine.UI.Image>())
        {
            itemImages.Add(_item);
        }
        foreach (UnityEngine.UI.Image _item in equippedItemsContainer.GetComponentsInChildren<UnityEngine.UI.Image>())
        {
            equippedItemImages.Add(_item);
        }

        initialized = true;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public void ResetMenuIsOpenState()
    {
        menuIsOpen = false;
    }
    public void ItemInspectMenu(int _itemSlot)
    {
        if (!targetEntityInventory.items[_itemSlot]) return;
        selectedItemSlot = _itemSlot;
        itemInspectMenu.OpenMenu();
        var menuContainer = itemInspectMenu.gameObject.transform.GetChild(0);
        menuContainer.GetComponent<RectTransform>().anchoredPosition = _itemSlot switch
        {
            0 => new Vector3(-617.25f, -572.5f, 0),
            1 => new Vector3(-617.25f, -572.5f-62.96f, 0),
            2 => new Vector3(-617.25f, -572.5f-(62.96f*2), 0),
            3 => new Vector3(-617.25f, -572.5f-(62.96f*3), 0),
            4 => new Vector3(-617.25f, -572.5f-(62.96f*4), 0),
            5 => new Vector3(-617.25f+279f, -572.5F, 0),
            6 => new Vector3(-617.25f+279f, -572.5f-62.96f, 0),
            7 => new Vector3(-617.25f+279f, -572.5f-(62.96f*2), 0),
            8 => new Vector3(-617.25f+279f, -572.5f-(62.96f*3), 0),
            9 => new Vector3(-617.25f+279f, -572.5f-(62.96f*4), 0),
            _ => menuContainer.transform.localPosition
        };
    }

    public void EquipItem()
    {
        // Check if the equip slot for the items category is empty
        var selectedItemCategory = targetEntityInventory.items[selectedItemSlot].category;
        // If not => store the item that is equipped, assign the current item to that slot, and set the current item to the stored item
        if (!targetEntityInventory.equippedItems[selectedItemCategory])
        {
            targetEntityInventory.equippedItems[selectedItemCategory] = targetEntityInventory.items[selectedItemSlot];
            targetEntityInventory.items[selectedItemSlot] = null;
        }
        // Else => assign the current item to that slot and clear the current item
        else
        {
            storedItem = targetEntityInventory.equippedItems[selectedItemCategory];
            targetEntityInventory.equippedItems[selectedItemCategory] = targetEntityInventory.items[selectedItemSlot];
            targetEntityInventory.items[selectedItemSlot] = storedItem;
        }
    }

    public void InspectItem()
    {
        switch (targetEntityInventory.items[selectedItemSlot])
        {
            case Item_Weapon _:
                Item_Weapon weapon = targetEntityInventory.items[selectedItemSlot] as Item_Weapon;
                string damageTypes = string.Join(", ", weapon.damageType);
                description[0].textLine = $"<color=#ff0000>{weapon.baseDamage} DMG | <color=#ff8600>{weapon.forceStrength} FRC | {(string.IsNullOrEmpty(damageTypes) ? "" : $"<color=yellow>{damageTypes} TYPE | ")} <color=white>{weapon.description}";
                break;
            case Item_Defense _:
                Item_Defense defense = targetEntityInventory.items[selectedItemSlot] as Item_Defense;
                string resistantTypes = string.Join(", ", defense.resistantTypes);
                string criticalTypes = string.Join(", ", defense.criticalTypes);
                description[0].textLine = $"<color=#223d81>{defense.baseDefense}  DEF | {(string.IsNullOrEmpty(resistantTypes) ? "" : $"<color=yellow>{resistantTypes} RES | ")} {(string.IsNullOrEmpty(criticalTypes) ? "" : $"<color=#9e0505>{criticalTypes} CRIT |")} <color=white>{defense.description}";
                break;
            case Item_Utility_Consumable _:
                Item_Utility_Consumable consumable = targetEntityInventory.items[selectedItemSlot] as Item_Utility_Consumable;
                description[0].textLine = consumable.effect switch
                {
                    "health" => $"<color=#19ea88>{consumable.amount}  HP | <color=white>{consumable.description}",
                    "speed" => $"<color=#ffbd23>{consumable.amount}  SPD | <color=white>{consumable.description}",
                    _ => $"<color=orange>{consumable.amount}  ??? | <color=white>{consumable.description}"
                };
                break;
            case Item_Utility_Throwable _:
                Item_Utility_Throwable throwable = targetEntityInventory.items[selectedItemSlot] as Item_Utility_Throwable;
                description[0].textLine = $"<color=#ffbd23>{throwable.speed} SPD | <color=#af48c0>{throwable.lifetime} TIME | <color=white>{throwable.description}";
                break;
            default:
                description[0].textLine = targetEntityInventory.items[selectedItemSlot].description;
                break;
        }
        FindObjectOfType<Menu_Textbox>().PrintText(description);
    }

    public void SwapItem()
    {
        
    }

    public void DiscardItem()
    {
        if (targetEntityInventory.items[selectedItemSlot].isDiscardable) targetEntityInventory.items[selectedItemSlot] = null;
    }
}

