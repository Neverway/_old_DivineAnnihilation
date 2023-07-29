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
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Trigger_Interactable))]
public class Trigger_Pickup : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private Item item;
    [SerializeField] private SpriteRenderer itemRenderer;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        if (itemRenderer) itemRenderer.sprite = item.inventoryIcon;
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    public void activate()
    {
        if (GetComponent<Trigger_Interactable>().targetEntity.gameObject.GetComponent<Entity_Inventory>().AddItem(item))
        {
            Destroy(gameObject.transform.parent.gameObject);
        }
    }
}

