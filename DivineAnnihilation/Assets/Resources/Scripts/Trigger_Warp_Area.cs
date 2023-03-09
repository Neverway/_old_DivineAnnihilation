//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Trigger_Warp_Area : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Vector3 exitOffset;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private float teleportDelay = 0.25f;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private Transform exitTarget;
    public UnityEvent OnPlayerTriggered;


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
	    if (other.CompareTag("Ent_Hitbox")) return;
	    if (other.gameObject.GetComponent<Entity_Player_Input>())
	    {
		    // Play transition here
		    OnPlayerTriggered.Invoke();
	    }

	    StartCoroutine(TeleportObject(other.gameObject));
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator TeleportObject(GameObject _object)
    {
	    yield return new WaitForSeconds(teleportDelay);
	    if (_object && exitTarget) _object.transform.position = exitTarget.position + exitOffset;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

