//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(Entity_Movement))]
[RequireComponent(typeof(Seeker))]
public class Entity_AI_Input : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("How close an entity has to be to a waypoint before it moves on to the next one")]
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
    private bool reachedEndOfPath;
    private float targetDistance;
    public Vector2 direction;
    
    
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
	    // Exit if no path has been created
	    if (path == null) return;
	    // Exit if at end of path
	    if (currentWaypoint >= path.vectorPath.Count)
	    {
		    reachedEndOfPath = true;
		    return;
	    }

	    reachedEndOfPath = false;


	    direction = ((Vector2)path.vectorPath[currentWaypoint] - entityRigidbody.position);
	    //Vector2 force = direction * speed * Time.deltaTime;
	    targetDistance = Vector2.Distance(gameObject.transform.position, followTarget.position);
	    HandlePathWaypoints();
	    FollowTarget();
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

    private void HandlePathWaypoints()
    {
	    // Get distance to next waypoint
	    float distance = Vector2.Distance(entityRigidbody.position, path.vectorPath[currentWaypoint]);
	    // Jump to next waypoint
	    if (distance < nextWaypointDistance) { currentWaypoint++; }
    }

    private void FollowTarget()
    {
	    if (!followingTarget) return;
	    
	    SetFollowSpeed();
	    
	    // Move towards target, when target is out of stoppingDistance
	    if (targetDistance > stoppingDistance) entityMovement.moveDirection = direction;
	    // Stop when in range of target
	    else entityMovement.moveDirection = new Vector2(0, 0);
	    
	    // Teleport to target if way too far
	    if (!teleportIfOutOfRange) return;
	    if (targetDistance >= outOfRangeDistance) gameObject.transform.position = followTarget.position;
    }

    private void SetFollowSpeed()
    {
	    // Switch to run speed if far away from target
	    if (targetDistance > slowdownDistance) entityMovement.SetMoveSpeed(entityMovement.sprintSpeed);
	    // Switch to walk speed as we get closer to target
	    else entityMovement.SetMoveSpeed(entityMovement.walkSpeed);
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

