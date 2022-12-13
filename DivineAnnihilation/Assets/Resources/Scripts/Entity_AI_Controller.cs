//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(Linear_Controller_2D))]
[RequireComponent(typeof(Seeker))]
public class Entity_AI_Controller : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2;
    [SerializeField] private float sprintSpeed = 2.5f;
    [Header("Pathfinding")]
    [SerializeField] private Transform target;
    [SerializeField] private float nextWaypointDistance = 3f;
    [SerializeField] private float slowdownDistance = 2f;
    [SerializeField] private float stoppingDistance = 1.5f;
    

    //=-----------------=
    // Private Variables
    //=-----------------=
    private Path path;
    private int currentWaypoint = 0;
    //private bool reachedEndOfPath = false;
    private float targetDistance;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Linear_Controller_2D linearController;
    private Seeker seeker;
    private Rigidbody2D entityRigidbody;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    linearController = GetComponent<Linear_Controller_2D>();
	    seeker = GetComponent<Seeker>();
	    entityRigidbody = GetComponent<Rigidbody2D>();

	    InvokeRepeating("UpdatePath", 0f, 0.5f);
    }

    private void Update()
    {
	    if (path == null) return;
		if (currentWaypoint >= path.vectorPath.Count)
		{
			//reachedEndOfPath = true;
			return;
		}
		//else reachedEndOfPath = false;

		// Get distance to target
		targetDistance = Vector2.Distance(gameObject.transform.position, target.position);
		
		SetMoveSpeed();
		
		// Get distance to next waypoint
		var distance = Vector2.Distance(entityRigidbody.position, path.vectorPath[currentWaypoint]);
		// Jump to next waypoint
		if (distance < nextWaypointDistance) currentWaypoint++;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void UpdatePath()
    {
	    if (!seeker.IsDone()) return;
	    seeker.StartPath(entityRigidbody.position, target.position, OnPathComplete);
    }

    private void OnPathComplete(Path _path)
    {
	    if (_path.error) return;
	    path = _path;
	    currentWaypoint = 0;
    }

    private void SetMoveSpeed()
    {
	    // Switch to run speed if far away from target
	    if (targetDistance > slowdownDistance) linearController.speed = sprintSpeed;
	    // Switch to walk speed as we get closer to target
	    else linearController.speed = walkSpeed;
	    // Move if far enough away from target
	    if (targetDistance > stoppingDistance) linearController.velocity = ((Vector2)path.vectorPath[currentWaypoint] - entityRigidbody.position);
	    // Stop when in range
	    else linearController.velocity = new Vector2(0, 0);
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

