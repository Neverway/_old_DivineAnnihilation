//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Interactable_Door : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private bool locked;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private SpriteRenderer objectRenderer;
    private GameObject colliderTrigger;
    [Header("Door Appearance")]
    [SerializeField] private Sprite doorClosedSprite;
    [SerializeField] private Sprite doorOpenSprite;
    [SerializeField] private AudioSource doorOpenSound;
    [SerializeField] private AudioSource doorCloseSound;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        objectRenderer = GetComponent<SpriteRenderer>();
        colliderTrigger = transform.GetChild(1).gameObject;
        if (locked) LockDoor();
        else UnlockDoor();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    public void UnlockDoor()
    {
        locked = false;
        if (colliderTrigger) colliderTrigger.SetActive(false);
        if (objectRenderer) objectRenderer.sprite = doorOpenSprite;
        if (doorCloseSound) doorOpenSound.Play();
    }
    
    public void LockDoor()
    {
        locked = true;
        if (colliderTrigger) colliderTrigger.SetActive(true);
        if (objectRenderer) objectRenderer.sprite = doorClosedSprite;
        if (doorCloseSound) doorCloseSound.Play();
    }
}