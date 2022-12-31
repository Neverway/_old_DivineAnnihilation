//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using Pathfinding;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Entity_Follower_Input))]
public class Entity_Chaser : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float alertedSenseRange = 7f;
    [SerializeField] private float lossOfInterestRange = 8f;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Path path;
    private int currentWaypoint;
    private float targetDistance;
    public Vector2 direction;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Follower_Input entityFollower;
    private Entity_Movement entityMovement;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    entityFollower = GetComponent<Entity_Follower_Input>();
	    entityMovement = GetComponent<Entity_Movement>();
    }

    private void Update()
    {
	    foreach (var entity in FindObjectsOfType<Entity_Player_Input>())
	    {
		    // Get distance to entity
		    var distance = Vector2.Distance(entity.gameObject.transform.position, transform.position);
		    // If entity is in range, target them
		    if (distance <= alertedSenseRange) entityFollower.followTarget = entity.gameObject.transform;
		    // Exit if there is no target;
		    if (!entityFollower.followTarget) return;
		    // If the entity is targeted & out of range, un-target them
		    if (entity.gameObject == entityFollower.followTarget.gameObject && distance >= lossOfInterestRange)
		    {
			    entityFollower.followTarget = null;
			    entityMovement.moveDirection = new Vector2(0, 0);
		    }
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

