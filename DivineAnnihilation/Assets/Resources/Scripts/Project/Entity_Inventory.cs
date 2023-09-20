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

public class Entity_Inventory : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Header("0-Util, 1-Weapon, 2-Magic")]
    [Range(0,2)] public int currentAction = 1;
    public List<Item> items = new List<Item>(10);
    public List<Item> equippedItems = new List<Item>(4);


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
    public bool AddItem(Item _item)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null)
            {
                items[i] = _item;
                return true;
            }
        }

        return false;
    }

    public void CycleAction(int direction)
    {
        if ((currentAction + direction) > 2)
        {
            currentAction = 0;
            print("1");
        }
        else if ((currentAction + direction) < 0)
        {
            currentAction = 2;
            print("2");
        }
        else
        {
            currentAction += direction;
            print("3");
        }
    }

    public void UseItem()
    {
        if (equippedItems[currentAction] == null) return;
        print(equippedItems[currentAction].GetType());
        // For a bladed weapon,
        // spawn a generic bladed weapon,
        //Instantiate(equippedItems[currentAction])
        // set the team,
        // set the graphic,
        // set the base damage,
        // set the damage type,
        
        // For a throwable item,
        // spawn a target retical 
        // once key is released spawn generic projectile
        // set the team,
        // set the graphic,
        // set the base damage,
        // set the damage type,
    }
}

