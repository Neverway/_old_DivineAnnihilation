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
using UnityEngine;

public class System_ItemPickups : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Items items;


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
        public Consumables[] consumables;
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
        public Sprite Sprite;
    }
    
    [Serializable]
    public class Bludgeoning
    {
        public string ID;
        public Sprite Sprite;
    }
    
    [Serializable]
    public class PoleArm
    {
        public string ID;
        public Sprite Sprite;
    }
    
    [Serializable]
    public class Ranged
    {
        public string ID;
        public Sprite Sprite;
    }
    
    [Serializable]
    public class Defense
    {
        public string ID;
        public Sprite Sprite;
    }
    
    [Serializable]
    public class Equipment
    {
        public string ID;
        public Sprite Sprite;
    }
    
    [Serializable]
    public class Consumables
    {
        public string ID;
        public Sprite Sprite;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

