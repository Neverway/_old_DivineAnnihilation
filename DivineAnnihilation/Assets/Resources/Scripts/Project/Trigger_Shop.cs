//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: 
// Purpose: 
// Applied to: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger_Shop : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool activated;
    public List<Textbox_Data> talkDialogue;
    public List<Item> buyables;
    public List<int> buyablesCost;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void OpenShop()
    {
        if (FindObjectOfType<System_MenuManager>().menuOpen || activated) return;
        var menuShop = FindObjectOfType<Menu_Shop>();
        menuShop.talkDialogue = talkDialogue;
        menuShop.buyables = buyables;
        menuShop.buyablesCost = buyablesCost;
        menuShop.currentTrigger = this;
        menuShop.GetComponent<UI_Menu>().OpenMenu();
        activated = true;
    }
    
    public IEnumerator Reactivate()
    {
        yield return new WaitForSeconds(0.25f);
        activated = false;
    }
}

