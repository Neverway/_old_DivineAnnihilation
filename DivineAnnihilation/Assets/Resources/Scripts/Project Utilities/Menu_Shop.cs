//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Project Utility
// Purpose: Provide functions for the buttons on the pause screen for this
//  project
// Applied to: The root of the pause menu UI
//
//=============================================================================

using System;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(UI_Menu))]
public class Menu_Shop : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public List<Textbox_Data> talkDialogue;
    public List<int> buyablesCost;
    public List<Item> buyables;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool menuIsOpen;
    private bool buyMenuIsOpen;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Menu menu;
    private Input_Actions.Player2DActions action;
    private System_SceneLoader sceneLoader;
    private System_MenuManager menuManager;
    public Trigger_Shop currentTrigger;
    private readonly Entity_Referencer entityReferencer = new Entity_Referencer();
    [SerializeField] private GameObject buyMenuContainer;
    [SerializeField] private List<Image> BuyItemImages;
    [SerializeField] private List<TMP_Text> BuyItemNames;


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
	    if (buyMenuIsOpen && action.Action.WasPressedThisFrame())
	    {
		    CloseBuyMenu();
	    }
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    public string GetItemStats(Item _item)
    {
        switch (_item)
        {
            case Item_Weapon weapon:
	            string damageTypes = string.Join(", ", weapon.damageType);
                return $"<color=#ff0000>{weapon.baseDamage} DMG | <color=#ff8600>{weapon.forceStrength} FRC | {(string.IsNullOrEmpty(damageTypes) ? "" : $"<color=yellow>{damageTypes} TYPE")}";
            case Item_Defense defense:
	            string resistantTypes = string.Join(", ", defense.resistantTypes);
                string criticalTypes = string.Join(", ", defense.criticalTypes);
                return $"<color=#223d81>{defense.baseDefense}  DEF | {(string.IsNullOrEmpty(resistantTypes) ? "" : $"<color=yellow>{resistantTypes} RES | ")} {(string.IsNullOrEmpty(criticalTypes) ? "" : $"<color=#9e0505>{criticalTypes} CRIT |")}";
            case Item_Utility_Consumable consumable:
	            return consumable.effect switch
                {
                    "health" => $"<color=#19ea88>{consumable.amount}  HP",
                    "speed" => $"<color=#ffbd23>{consumable.amount}  SPD",
                    _ => $"<color=orange>{consumable.amount}  ???"
                };
            case Item_Utility_Throwable throwable:
	            return $"<color=#ffbd23>{throwable.speed} SPD | <color=#af48c0>{throwable.lifetime} TIME";
            default:
	            return "";
        }
    }
    
    private void CloseBuyMenu()
    {
	    buyMenuContainer.SetActive(false);
	    EventSystem.current.SetSelectedGameObject(menu.selectedButtonWhenOpened);
	    buyMenuIsOpen = false;
    }
    
    private void OnEnable()    { Menu_Textbox.TextboxFinished += OnTextboxFinished; }
    private void OnDisable() { Menu_Textbox.TextboxFinished -= OnTextboxFinished; }
    
    private void OnTextboxFinished() 
    {
	    StartCoroutine(currentTrigger.Reactivate());
    }

    //=-----------------=
    // External Functions
    //=-----------------=
    public void Talk()
    {
	    menu.CloseMenu();
	    menuIsOpen = false;
	    FindObjectOfType<Menu_Textbox>().PrintText(talkDialogue);
	    OnTextboxFinished();
    }
    
    public void OpenBuyMenu()
    {
	    buyMenuContainer.SetActive(true);
	    EventSystem.current.SetSelectedGameObject(BuyItemImages[0].transform.parent.gameObject);
	    for (int i = 0; i < BuyItemImages.Count; i++)
	    {
		    print(i);
		    BuyItemImages[i].sprite = buyables[i].inventoryIcon;
		    BuyItemNames[i].text = 
			    $"<b><color=#fff97e>[{buyablesCost[i]}g]</b><color=white> {buyables[i].itemName} | <size=28>{GetItemStats(buyables[i])}";
	    }

	    buyMenuIsOpen = true;
    }

    public void BuyItem(int _slot)
    {
	    if (entityReferencer.GetPlayerEntity().currentGold < buyablesCost[_slot]) return;
	    if (entityReferencer.GetPlayerEntity().GetComponent<Entity_Inventory>().AddItem(buyables[_slot]))
	    {
		    entityReferencer.GetPlayerEntity().currentGold -= buyablesCost[_slot];
	    }
    }
    
    public void CloseMenu()
    {
	    menu.CloseMenu();
	    StartCoroutine(currentTrigger.Reactivate());
	    menuIsOpen = false;
    }
}

