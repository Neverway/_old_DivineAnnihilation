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
using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;

public class Action_Shelf : MonoBehaviour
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
    [SerializeField] private List<Sprite> actionTypeSprites;
    [SerializeField] private Image leftActionImage;
    [SerializeField] private Image centerActionImage;
    [SerializeField] private Image rightActionImage;
    [SerializeField] private Entity_Inventory targetEntity;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public void Update()
    {
        switch (targetEntity.currentAction)
        {
            // Utility is active (0)
            case 0:
                // Left action
                leftActionImage.sprite = targetEntity.equippedItems[2] ? targetEntity.equippedItems[2].inventoryIcon : actionTypeSprites[2];
                // Center action
                centerActionImage.sprite = targetEntity.equippedItems[0] ? targetEntity.equippedItems[0].inventoryIcon : actionTypeSprites[0];
                // Right action
                rightActionImage.sprite = targetEntity.equippedItems[1] ? targetEntity.equippedItems[1].inventoryIcon : actionTypeSprites[1];
                break;
            // Weapon is active (1)
            case 1:
                // Left action
                leftActionImage.sprite = targetEntity.equippedItems[0] ? targetEntity.equippedItems[0].inventoryIcon : actionTypeSprites[0];
                // Center action
                centerActionImage.sprite = targetEntity.equippedItems[1] ? targetEntity.equippedItems[1].inventoryIcon : actionTypeSprites[1];
                // Right action
                rightActionImage.sprite = targetEntity.equippedItems[2] ? targetEntity.equippedItems[2].inventoryIcon : actionTypeSprites[2];
                break;
            // Magic is active (2)
            case 2:
                // Left action
                leftActionImage.sprite = targetEntity.equippedItems[1] ? targetEntity.equippedItems[1].inventoryIcon : actionTypeSprites[1];
                // Center action
                centerActionImage.sprite = targetEntity.equippedItems[2] ? targetEntity.equippedItems[2].inventoryIcon : actionTypeSprites[2];
                // Right action
                rightActionImage.sprite = targetEntity.equippedItems[0] ? targetEntity.equippedItems[0].inventoryIcon : actionTypeSprites[0];
                break;
        }
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

