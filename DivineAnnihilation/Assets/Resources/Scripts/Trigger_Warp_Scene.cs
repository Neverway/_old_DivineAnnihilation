//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trigger_Warp_Scene : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private SceneAsset targetScene;
    [SerializeField] private bool useRelativeExitPosition;
    [SerializeField] private Vector3 nextRoomExitPosition;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private const float teleportDelay = 0.25f;


    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void OnDrawGizmos()
    {
	    Gizmos.color = new Color(0.4f,0.2f,0.5f,0.1f);
	    if (!targetScene) return;
	    if (useRelativeExitPosition)
	    {
		    Gizmos.DrawLine(transform.position, transform.position+nextRoomExitPosition);
		    Gizmos.DrawIcon(transform.position+nextRoomExitPosition, "trigger_warp_exit.png", true);
	    }
	    else
	    {
		    Gizmos.DrawLine(transform.position, nextRoomExitPosition);
		    Gizmos.DrawIcon(nextRoomExitPosition, "trigger_warp_exit.png", true);
	    }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (other.gameObject.GetComponent<Entity_Player_Input>())
	    {
		    // Play transition here
		    StartCoroutine(TeleportObject(other.gameObject));
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator TeleportObject(GameObject _object)
    {
	    yield return new WaitForSeconds(teleportDelay);
	    
	    if (useRelativeExitPosition)
	    {
		    PlayerPrefs.SetFloat("NextRoomX", transform.position.x+nextRoomExitPosition.x);
		    PlayerPrefs.SetFloat("NextRoomY", transform.position.y+nextRoomExitPosition.y);
	    }
	    else
	    {
		    PlayerPrefs.SetFloat("NextRoomX", nextRoomExitPosition.x);
		    PlayerPrefs.SetFloat("NextRoomY", nextRoomExitPosition.y);
	    }
	    
	    PlayerPrefs.SetInt("LoadingNewRoom", 1);
	    
	    PlayerPrefs.SetString("CurrentRoom", targetScene.name);
	    SceneManager.LoadScene(targetScene.name);
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

