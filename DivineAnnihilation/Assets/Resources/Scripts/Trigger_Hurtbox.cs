//========== Neverway 2022 Project Script | Written by Unknown Dev ============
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

public class Trigger_Hurtbox : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float damageAmount;
    public float triggerLifetime;
    public bool destroyOnActivated;
    public float lifetimeOnActivated;
    public Entity_Stats targetEntity;
    public bool inTrigger;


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
        if (triggerLifetime > 0) Destroy(gameObject, triggerLifetime);
    }

    private void Update()
    {
        if (!inTrigger) return;
        targetEntity.ModifyHealthValue(-damageAmount);
        if (!destroyOnActivated) return;
        Destroy(gameObject, lifetimeOnActivated);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Entity_Stats>()) return;
        targetEntity = other.GetComponent<Entity_Stats>();
        inTrigger = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.GetComponent<Entity_Stats>()) return;
        inTrigger = false;
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

