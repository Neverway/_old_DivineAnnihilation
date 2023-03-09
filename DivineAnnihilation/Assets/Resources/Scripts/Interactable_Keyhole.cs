//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Interactable_Keyhole : MonoBehaviour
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
    public GameObject[] targetObjects;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
    }

    private void OnDrawGizmos()
    {
        foreach (var targetObject in targetObjects)
        {
            Gizmos.DrawLine(transform.position, targetObject.transform.position);    
        }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}