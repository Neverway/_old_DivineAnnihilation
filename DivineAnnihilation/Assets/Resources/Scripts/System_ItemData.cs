//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class System_ItemData : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public ItemDatabase itemDatabase;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	
    }

    private void Update()
    {
	
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    [Serializable]
    public class ItemDatabase
    {
	    public Item[] Items;
	    public Utility[] Utilities;
	    public Weapon[] Weapons;
	    public Spell[] Spells;
	    public Defense[] Defenses;
    }
    
    [Serializable]
    public class Item
    {
	    public string name;
	    public Sprite graphic;
	    public string description;
    }
    
    [Serializable]
    public class Utility
    {
	    public string name;
	    public Sprite graphic;
	    public string description;
	    public GameObject spawnPrefab;
    }
    
    [Serializable]
    public class Weapon
    {
	    public string name;
	    public Sprite graphic;
	    public string description;
	    public float damage;
	    public float knockback;
	    [Header("1=Bladed, 2=Bludgeoning, 3=PoleArm, 4=Ranged")]
	    [Range(1, 4)] public int weaponType;
	    [Tooltip("Only used for weaponTypes 2 & 3")]
	    public float chargeRate;
	    [Tooltip("Only used for weaponTypes 2 & 3")]
	    public float chargeTime;
	    [Tooltip("Only used for weaponType 4")]
	    public GameObject projectile;
    }
    
    [Serializable]
    public class Spell
    {
	    public string name;
	    public Sprite graphic;
	    public string description;
	    [Header("1=Fireball, 2=AreaOfEffect, 5=EnemySeeking")]
	    [Range(1, 3)] public int projectileType;
    }
    
    [Serializable]
    public class Defense
    {
	    public string name;
	    public Sprite graphic;
	    public string description;
	    public float damageReduction;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

