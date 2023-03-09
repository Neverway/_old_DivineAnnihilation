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


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool locked;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private SpriteRenderer objectRenderer;
    [SerializeField] private Sprite DoorClosedSprite;
    [SerializeField] private Sprite DoorOpenSprite;
    [SerializeField] private AudioSource doorOpenSound;
    [SerializeField] private AudioSource doorCloseSound;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        objectRenderer = GetComponent<SpriteRenderer>();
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
        if (objectRenderer) objectRenderer.sprite = DoorOpenSprite;
        if (doorCloseSound) doorOpenSound.Play();
    }
    
    public void LockDoor()
    {
        locked = true;
        if (objectRenderer) objectRenderer.sprite = DoorClosedSprite;
        if (doorCloseSound) doorCloseSound.Play();
    }
}