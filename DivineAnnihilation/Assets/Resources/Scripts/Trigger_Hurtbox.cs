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
using UnityEditor.UIElements;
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
    public string[] hurtsEntitiesOnTag;


    //=-----------------=
    // Private Variables
    //=-----------------=
    public List<GameObject> targetEntities;
    
    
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
        foreach (var entity in targetEntities)
        {
            entity.GetComponent<Entity_Stats>().ModifyHealthValue(-damageAmount);
        }
        if (!destroyOnActivated) return;
        Destroy(gameObject, lifetimeOnActivated);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        for (int i = 0; i < hurtsEntitiesOnTag.Length; i++)
        {
            if (other.CompareTag(hurtsEntitiesOnTag[i]))
            {
                targetEntities.Add(other.gameObject);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        for (int i = 0; i < hurtsEntitiesOnTag.Length; i++)
        {
            if (other.CompareTag(hurtsEntitiesOnTag[i]))
            {
                targetEntities.Remove(other.gameObject);
            }
        }
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

