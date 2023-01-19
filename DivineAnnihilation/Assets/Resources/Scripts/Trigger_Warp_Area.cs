//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger_Warp_Area : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Vector3 exitOffset;
    public string[] teleportEntitiesOnTag;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private float teleportDelay = 0.25f;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private Transform exitTarget;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void OnDrawGizmos()
    {
	    Gizmos.color = new Color(0.4f,0.2f,0.5f,0.1f);
	    if (!exitTarget) return;
	    Gizmos.DrawLine(transform.position, exitTarget.position);
	    Gizmos.DrawIcon(exitTarget.position+exitOffset, "trigger_warp_exit.png", true);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (other.gameObject.GetComponent<Entity_Player_Input>())
	    {
		    // Play transition here
	    }

	    for (int i = 0; i < teleportEntitiesOnTag.Length; i++)
	    {
		    if (other.CompareTag(teleportEntitiesOnTag[i]))
		    {
			    StartCoroutine(TeleportObject(other.gameObject));
		    }
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator TeleportObject(GameObject _object)
    {
	    yield return new WaitForSeconds(teleportDelay);
	    _object.transform.position = exitTarget.position + exitOffset;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

