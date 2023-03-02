//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class System_ItemPickups : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Items items;
    public Sprite unknownIcon;
    public Sprite blankIcon;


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
    // Magic, Weapon, Defense, Consumable, Utility
    [Serializable]
    public class Items
    {
        public Weapons weapons;
        public Defense[] defense;
        public Defense[] equipment;
        public Consumable[] consumables;
    }
    
    [Serializable]
    public class Weapons
    {
        public Bladed[] bladed;
        public Bludgeoning[] bludgeoning;
        public PoleArm[] poleArm;
        public Ranged[] ranged;
    }
    
    [Serializable]
    public class Bladed
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable = true;
        public float damage = 30f;
        public float knockbackForce = 10f;
        public float knockbackDuration = 0.15f;
    }
    
    [Serializable]
    public class Bludgeoning
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable;
        public float damageStart;
        public float damageMaxCharge;
        public float knockbackForceStart;
        public float knockbackForceMaxCharge;
        public float knockbackDuration;
    }
    
    [Serializable]
    public class PoleArm
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable;
        public float damageStart;
        public float damageMaxCharge;
        public float knockbackForceStart;
        public float knockbackForceMaxCharge;
        public float knockbackDuration;
    }
    
    [Serializable]
    public class Ranged
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable;
        public float damage;
        public float knockbackForce;
        public float knockbackDuration;
    }
    
    [Serializable]
    public class Defense
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable;
    }
    
    [Serializable]
    public class Equipment
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable;
    }
    
    [Serializable]
    public class Consumable
    {
        public string ID;
        public Sprite sprite;
        public string description;
        public bool discardable;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public string GetItemClass(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return "Bladed"; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return "Bludgeoning"; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return "Pole-Arm"; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return "Ranged"; }
        foreach (var item in items.defense) { if (item.ID == _itemID) return "Defense"; }
        foreach (var item in items.equipment) { if (item.ID == _itemID) return "Equipment"; }
        foreach (var item in items.consumables) { if (item.ID == _itemID) return "Consumable"; }
        return "Unknown";
    }
    
    public string GetItemGroup(string _itemID)
    {
        var itemClass = GetItemClass(_itemID);
        if (itemClass is "Bladed" or "Bludgeoning" or "Pole-Arm" or "Ranged" or "Equipment") return "Equipment";
        return "Item";
    }
    
    public Sprite GetItemIcon(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return item.sprite; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.sprite; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.sprite; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return item.sprite; }
        foreach (var item in items.defense) { if (item.ID == _itemID) return item.sprite; }
        foreach (var item in items.equipment) { if (item.ID == _itemID) return item.sprite; }
        foreach (var item in items.consumables) { if (item.ID == _itemID) return item.sprite; }
        return unknownIcon;
    }
    
    public String GetItemDescription(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return item.description; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.description; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.description; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return item.description; }
        foreach (var item in items.defense) { if (item.ID == _itemID) return item.description; }
        foreach (var item in items.equipment) { if (item.ID == _itemID) return item.description; }
        foreach (var item in items.consumables) { if (item.ID == _itemID) return item.description; }
        return "Unknown";
    }
    
    public bool GetItemDiscardable(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return item.discardable; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.discardable; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.discardable; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return item.discardable; }
        foreach (var item in items.defense) { if (item.ID == _itemID) return item.discardable; }
        foreach (var item in items.equipment) { if (item.ID == _itemID) return item.discardable; }
        foreach (var item in items.consumables) { if (item.ID == _itemID) return item.discardable; }
        return false;
    }

    public float GetWeaponDamage(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return item.damage; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.damageStart; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.damageStart; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return item.damage; }
        return 1;
    }

    public float GetWeaponDamageMaxCharge(string _itemID)
    {
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.damageMaxCharge; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.damageMaxCharge; }
        return 1;
    }

    public float GetWeaponKnockbackForce(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return item.knockbackForce; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.knockbackForceStart; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.knockbackForceStart; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return item.knockbackForce; }
        return 1;
    }

    public float GetWeaponKnockbackForceMaxCharge(string _itemID)
    {
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.knockbackForceMaxCharge; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.knockbackForceMaxCharge; }
        return 1;
    }

    public float GetWeaponEffectDuration(string _itemID)
    {
        foreach (var item in items.weapons.bladed) { if (item.ID == _itemID) return item.knockbackDuration; }
        foreach (var item in items.weapons.bludgeoning) { if (item.ID == _itemID) return item.knockbackDuration; }
        foreach (var item in items.weapons.poleArm) { if (item.ID == _itemID) return item.knockbackDuration; }
        foreach (var item in items.weapons.ranged) { if (item.ID == _itemID) return item.knockbackDuration; }
        return 1;
    }
}

