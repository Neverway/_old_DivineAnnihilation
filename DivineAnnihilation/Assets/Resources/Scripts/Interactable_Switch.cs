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
    public bool debugFlipSwitch;
        [Header("Key Options")]
    [Tooltip("If true, if the item is found, the item is removed from the players inventory on interaction")] 
    public bool consumesItem;
    [Tooltip("If true, the player can take the key back out")] 
    public bool canRemoveKey;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool initialized;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private SpriteRenderer objectRenderer;
    private Collider2D trigger;
    [Header("Switch Appearance")]
    [SerializeField] private Sprite SwitchActiveSprite;
    [SerializeField] private Sprite SwitchInactiveSprite;
    public Events[] events;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        objectRenderer = GetComponent<SpriteRenderer>();
        trigger = transform.GetChild(0).GetComponent<Collider2D>();
    }
    
    private void OnDrawGizmos()
    {
        foreach (var _event in events)
        {
                Gizmos.DrawLine(transform.position, _event.targetObject.transform.position);    
        }
    }

    private void Update()
    {
        if (debugFlipSwitch)
        {
            debugFlipSwitch = false;
            FlipSwitch();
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
        if (objectRenderer) objectRenderer.sprite = SwitchActiveSprite;
        foreach (var _event in events)
        {
            if (!_event.targetObject) return;
            var doorTarget = _event.targetObject.GetComponent<Interactable_Door>();
            switch (_event.OnActivated)
            {
                case 0:
                    return;
                case 1 when doorTarget:
                    doorTarget.UnlockDoor();
                    break;
                case 2 when doorTarget:
                    doorTarget.LockDoor();
                    break;
                case 3:
                    Destroy(_event.targetObject);
                    break;
            }
        }
    }

    private void Deactivate()
    {
        if (objectRenderer) objectRenderer.sprite = SwitchInactiveSprite;
        foreach (var _event in events)
        {
            var doorTarget = _event.targetObject.GetComponent<Interactable_Door>();
            switch (_event.OnDeactivated)
            {
                case 0:
                    return;
                case 1 when doorTarget:
                    doorTarget.UnlockDoor();
                    break;
                case 2 when doorTarget:
                    doorTarget.LockDoor();
                    break;
                case 3:
                    Destroy(_event.targetObject);
                    break;
            }
        }
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public void FlipSwitch()
    {
        active = !active;
        switch (active)
        {
            case true:
                Activate();
                break;
            case false:
                Deactivate();
                break;
        }
    }
}