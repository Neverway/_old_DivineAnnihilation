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

public class Object_LiveThrowable : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool explodesWhenTouchingEntity;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    public Item_Utility_Throwable throwable;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
        StartCoroutine(ActivateEntityTriggeredExplosions());
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=
    public IEnumerator ActivateEntityTriggeredExplosions()
    {
        yield return new WaitForSeconds(0.15f);
        explodesWhenTouchingEntity = true;
    }

    private void Explode()
    {
        if (!throwable.hitObject)
        {
            print("No hit");
            Destroy(gameObject, throwable.lifetime);
        }
        else
        {
            var liveItem = Instantiate(throwable.hitObject, transform.position, new Quaternion());
            Destroy(liveItem, 1f);
            Destroy(gameObject);
        }
    }

    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public IEnumerator ActivateSubAction(float time)
    {
        yield return new WaitForSeconds(time);
        Explode();
    }

    public void EntityContactExplode()
    {
        if (!explodesWhenTouchingEntity) return;
        print("LKAM");
        StopAllCoroutines();
        Explode();
    }
}

