//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;

[RequireComponent(typeof(Entity_Movement))]
public class Entity_Player_Input : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 movement;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Movement entityMovement;
    private Entity_Actions entityActions;
    private UI_Shelf_Action shelfAction;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    entityMovement = GetComponent<Entity_Movement>();
	    entityActions = GetComponent<Entity_Actions>();

	    if (PlayerPrefs.GetInt("LoadingNewRoom", 1) != 1) return;
	    transform.position = new Vector3(
		    PlayerPrefs.GetFloat("NextRoomX", 0),
		    PlayerPrefs.GetFloat("NextRoomY", 0));
	    PlayerPrefs.SetInt("LoadingNewRoom", 0);
    }

    private void Update()
    {
	    // Horizontal
	    if (Input.GetButton("MoveLeft") || Input.GetAxisRaw("MoveLeft") >= 0.01f) movement.x = -1;
	    else if (Input.GetButton("MoveRight") || Input.GetAxisRaw("MoveRight") >= 0.01f) movement.x = 1;
	    else movement.x = 0;
	    
	    // Vertical
	    if (Input.GetButton("MoveUp") || Input.GetAxisRaw("MoveUp") >= 0.01f) movement.y = 1;
	    else if (Input.GetButton("MoveDown") || Input.GetAxisRaw("MoveDown") >= 0.01f) movement.y = -1;
	    else movement.y = 0;
	    
	    // Sprinting
	    if (Input.GetButton("Action")) entityMovement.SetMoveSpeed(entityMovement.sprintSpeed);
	    else if (Input.GetButtonUp("Action")) entityMovement.SetMoveSpeed(entityMovement.walkSpeed);

	    // Apply player movement to entity
	    entityMovement.moveDirection = movement;
	    
	    // Interact
	    if (Input.GetButton("Interact") && entityActions && PlayerPrefs.GetInt("CurrentShelfAction", 0)==0) 
		    entityActions.UseWeapon(); // Replace UseWeapon with generic ExecuteAction function
	    if (Input.GetButtonUp("Interact") && entityActions && PlayerPrefs.GetInt("CurrentShelfAction", 0) == 0)
		    entityActions.ReleaseWeapon();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

