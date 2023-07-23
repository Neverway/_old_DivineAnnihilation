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
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Menu menu;
    private Input_Actions.Player2DActions action;
    private System_MenuManager menuManager;
    public List<Image> itemImages = new List<Image>();
    public List<TMP_Text> itemNames = new List<TMP_Text>();
    [SerializeField] private Entity_Inventory targetEntityInventory;
    [SerializeField] private GameObject itemsContainer;
    [SerializeField] private GameObject keyItemsContainer;
    [SerializeField] private Sprite blankItemSprite;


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
            print("test");
            if (!menuIsOpen && !menuManager.menuOpen) menu.OpenMenu();
            if (menuIsOpen) menu.CloseMenu();
            menuIsOpen = !menuIsOpen;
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

        initialized = true;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

