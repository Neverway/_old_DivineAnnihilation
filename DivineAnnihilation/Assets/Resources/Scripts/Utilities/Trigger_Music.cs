//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Utility
// Purpose: When a player activates the trigger, fade to the specified track
//     from whatever is currently playing
// Applied to: 
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger_Music : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private bool disableAfterUse;
    [SerializeField] private bool activateOnSceneStart;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool inTrigger;
    private bool activated;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private System_MusicManager musicManager;
    private readonly Entity_Referencer entityReferencer = new Entity_Referencer();
    [SerializeField] public AudioClip targetTrack;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    musicManager = FindObjectOfType<System_MusicManager>();
	    if (activateOnSceneStart) StartCoroutine(ActivateMusicTrigger(0.5f));
    }

    private void Update()
    {
	    if (inTrigger && !activated && musicManager)
	    {
		    StartCoroutine(ActivateMusicTrigger(0));
	    }

	    if (!inTrigger) activated = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (!other.CompareTag("Entity") ||  other.name == "[Trigger] Hurtbox") return;
	    var targetEnt = other.gameObject.transform.parent.GetComponent<Entity>();
	    if (!targetEnt) return;
	    if (targetEnt == entityReferencer.GetPlayerEntity()) inTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
	    if (!other.CompareTag("Entity") ||  other.name == "[Trigger] Hurtbox") return;
	    var targetEnt = other.gameObject.transform.parent.GetComponent<Entity>();
	    if (!targetEnt) return;
	    if (targetEnt == entityReferencer.GetPlayerEntity()) inTrigger = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
	    if (!other.CompareTag("Entity") ||  other.name == "[Trigger] Hurtbox") return;
	    var targetEnt = other.gameObject.transform.parent.GetComponent<Entity>();
	    if (!targetEnt) return;
	    if (targetEnt == entityReferencer.GetPlayerEntity()) inTrigger = false;
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator ActivateMusicTrigger(float _delay)
    {
	    yield return new WaitForSeconds(_delay);
	    if (!musicManager) musicManager = FindObjectOfType<System_MusicManager>();
	    musicManager.SetSecondaryChannel(targetTrack);
	    musicManager.CrossFadeTracks();
	    if (disableAfterUse) Destroy(gameObject, 0.2f);
	    activated = true;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

