//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(Entity_Movement))]
[RequireComponent(typeof(Seeker))]
public class Entity_AI_Input1 : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float nextWaypointDistance = 3f;
    [SerializeField] private float slowdownDistance = 2f;
    [SerializeField] private float stoppingDistance = 1.5f;
    [SerializeField] private float outOfRangeDistance = 10f;
    [SerializeField] private bool teleportIfOutOfRange = true;
    [SerializeField] private bool followingTarget = true;
    [SerializeField] private Transform followTarget;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Path path;
    private int currentWaypoint;
    private float targetDistance;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Movement entityMovement;
    private Rigidbody2D entityRigidbody;
    private Seeker seeker;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    entityMovement = GetComponent<Entity_Movement>();
	    entityRigidbody = GetComponent<Rigidbody2D>();
	    seeker = GetComponent<Seeker>();

	    InvokeRepeating("UpdatePath", 0f, 0.5f);
    }

    private void Update()
    {
	    // Exit if no path has been created or reached end of path
	    if (path == null || currentWaypoint >= path.vectorPath.Count) return;
	    // Get distance to target
	    targetDistance = Vector2.Distance(gameObject.transform.position, followTarget.position);
		
		Pathing();
		Movement();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void UpdatePath()
    {
	    if (!seeker.IsDone()) return;
	    seeker.StartPath(entityRigidbody.position, followTarget.position, OnPathComplete);
    }

    private void OnPathComplete(Path _path)
    {
	    if (_path.error) return;
	    path = _path;
	    currentWaypoint = 0;
    }

	private void Pathing()
	{
		// Get distance to next waypoint
		var distance = Vector2.Distance(entityRigidbody.position, path.vectorPath[currentWaypoint]);
		// Jump to next waypoint
		if (distance < nextWaypointDistance) currentWaypoint++;
	}

	private void SetMovementSpeed()
	{
	    // Switch to run speed if far away from target
	    if (targetDistance > slowdownDistance) entityMovement.SetMoveSpeed(entityMovement.sprintSpeed);
	    // Switch to walk speed as we get closer to target
	    else entityMovement.SetMoveSpeed(entityMovement.walkSpeed);
	}

	private void Movement()
	{
	    SetMovementSpeed();
	    // Move if far enough away from target
	    if (targetDistance > stoppingDistance && followingTarget)
	    {
		    entityMovement.moveDirection = ((Vector2)path.vectorPath[currentWaypoint] - entityRigidbody.position);
	    }
	    // Stop when in range
	    else entityMovement.moveDirection = new Vector2(0, 0);
	    // Teleport if way too far away from target
	    if (targetDistance >= outOfRangeDistance && teleportIfOutOfRange && followingTarget)
	    {
		    gameObject.transform.position = followTarget.position;
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

