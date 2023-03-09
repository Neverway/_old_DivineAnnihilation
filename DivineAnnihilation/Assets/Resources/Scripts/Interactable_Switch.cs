//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Interactable_Switch : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("What item is required to activate the switch, If left blank, Key Options are ignored and interactable acts like a toggleable switch")] 
    public string requiredKeyItemID;
    public bool active;
    [Header("Key Options")]
    [Tooltip("If true, if the item is found, the item is removed from the players inventory on interaction")] 
    public bool consumesItem;
    [Tooltip("If true, the player can take the key back out")] 
    public bool canRemoveKey;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private SpriteRenderer objectRenderer;
    [Header("Switch Appearance")]
    [SerializeField] private Sprite SwitchActiveSprite;
    [SerializeField] private Sprite SwitchInactiveSprite;
    public Events[] events;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void OnDrawGizmos()
    {
        foreach (var _event in events)
        {
                Gizmos.DrawLine(transform.position, _event.targetObject.transform.position);    
        }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    [Serializable]
    public class Events
    {
        public GameObject targetObject;
        [Header("0-Do nothing, 1-Unlock, 2-Lock, 3-Destroy gameObject")]
        [Range(0,3)] public int OnActivated;
        [Range(0,3)] public int OnDeactivated;
    }

    private void Activate()
    {
        
    }

    private void Deactivate()
    {
        
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}