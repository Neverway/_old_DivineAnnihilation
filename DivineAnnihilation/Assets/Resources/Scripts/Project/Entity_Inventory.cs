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
using Unity.Mathematics;
using Unity.VisualScripting;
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
    private bool currentlyUsingItem;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    public GameObject bladedWeaponPrefab;
    public GameObject throwableUtilityPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=


    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator UseDelay(float time)
    {
        currentlyUsingItem = true;
        yield return new WaitForSeconds(time);
        currentlyUsingItem = false;
    }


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
        if (equippedItems[currentAction] == null || currentlyUsingItem) return;

        var entity = gameObject.GetComponent<Entity>();

        // For a bladed weapon,
        if (equippedItems[currentAction] is Item_Weapon itemWeapon)
        {
            // spawn a generic bladed weapon,
            var liveItem = Instantiate(bladedWeaponPrefab, this.transform.position, entity.GetFaceDirection(-90), this.transform);
            // set the graphic,
            liveItem.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = equippedItems[currentAction].inventoryIcon;
            // set the damage team,
            liveItem.transform.GetChild(1).GetComponent<Trigger_Damage>().teamGroups = entity.stats.teamGroups;
            // set the base damage,
            liveItem.transform.GetChild(1).GetComponent<Trigger_Damage>().damageAmount = itemWeapon.baseDamage;
            // set the damage type,
            // Damage trigger does not accept damage type yet
            // set the knock back force,
            liveItem.transform.GetChild(2).GetComponent<Trigger_Force>().forceStrength = itemWeapon.forceStrength;
            // set the knock back delay,
            liveItem.transform.GetChild(2).GetComponent<Trigger_Force>().removeEffectDelay = itemWeapon.removeForceDelay;
            // set the object's life time
            Destroy(liveItem, 0.5f);
            StartCoroutine(UseDelay(0.75f));
        }
        
        // For a consumable utility,
        else if (equippedItems[currentAction] is Item_Utility_Consumable itemUtilityConsumable)
        {
            // Check the status effect
            switch (itemUtilityConsumable.effect)
            {
                case "health":
                    entity.AddHealth(itemUtilityConsumable.amount);
                    break;
                default:
                    break;
            }
            StartCoroutine(UseDelay(0.75f));
        }
        
        // For a throwable utility,
        else if (equippedItems[currentAction] is Item_Utility_Throwable itemUtilityThrowable)
        {
            // spawn a generic bladed weapon,
            var liveItem = Instantiate(throwableUtilityPrefab, this.transform.position, entity.GetFaceDirection(-90));
            // set the graphic,
            liveItem.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = equippedItems[currentAction].inventoryIcon;
            // set the damage team,
            liveItem.transform.GetChild(1).GetComponent<Trigger_Damage>().teamGroups = entity.stats.teamGroups;
            // set the base damage,
            liveItem.transform.GetChild(1).GetComponent<Trigger_Damage>().damageAmount = itemUtilityThrowable.baseDamage;
            // set the damage type,
            // Damage trigger does not accept damage type yet
            // set the knock back force,
            liveItem.transform.GetChild(2).GetComponent<Trigger_Force>().forceStrength = itemUtilityThrowable.forceStrength;
            // set the knock back delay,
            liveItem.transform.GetChild(2).GetComponent<Trigger_Force>().removeEffectDelay = itemUtilityThrowable.removeForceDelay;
            // set the knock back team,
            liveItem.transform.GetChild(2).GetComponent<Trigger_Force>().teamGroups = entity.stats.teamGroups;
            // set the speed of the object
            liveItem.GetComponent<Rigidbody2D>().AddForce(liveItem.transform.up*itemUtilityThrowable.speed, ForceMode2D.Impulse);
            // set the drag of the object
            liveItem.GetComponent<Rigidbody2D>().drag = itemUtilityThrowable.drag;
            // set the object's life time
            liveItem.GetComponent<Object_LiveThrowable>().throwable = equippedItems[currentAction] as Item_Utility_Throwable;
            StartCoroutine(liveItem.GetComponent<Object_LiveThrowable>().ActivateSubAction(itemUtilityThrowable.lifetime));
            StartCoroutine(UseDelay(0.25f));
        }
    }
}

