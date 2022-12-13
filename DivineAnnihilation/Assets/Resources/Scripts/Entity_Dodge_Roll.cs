//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Entity_Animator))]
public class Entity_Dodge_Roll : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    private float tapSpeed = 0.23f;
    public float dodgeMovementSpeed = 16f;
    public float dodgeAirtimeDuration = 0.3f;
    public float dodgeCooldownDuration = 1.3f;
    public bool dodgeOnCooldown;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 dodgeMovement;
    private float ActionLastTapTime = 0;     // The time that has passed since the last time the [B]/[Action] button was pressed
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Animator entityAnimator;
    private Linear_Controller_2D linearController;
    private Entity_Player_Controller playerController;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    entityAnimator = gameObject.GetComponent<Entity_Animator>();
	    linearController = gameObject.GetComponent<Linear_Controller_2D>();
	    playerController = gameObject.GetComponent<Entity_Player_Controller>();
    }

    private IEnumerator DodgeRoll()
    {
	    yield return new WaitForSeconds(dodgeAirtimeDuration);
	    dodgeMovement = new Vector2(0,0);
	    linearController.velocity = new Vector2(0, 0);
	    dodgeOnCooldown = true;
	    yield return new WaitForSeconds(dodgeCooldownDuration);
	    dodgeOnCooldown = false;
    }

    private void Update()
    {
	    // Roll
	    if (!Input.GetButtonDown("Action") || dodgeMovement.x != 0 || dodgeMovement.y != 0 || dodgeOnCooldown) return;
	    if((Time.time - ActionLastTapTime) < tapSpeed)
	    { 
		    print("WOW!");
		    StartCoroutine(DodgeRoll());
		    /*
		    if (Entity_Animator.idleDirection.y <= -0.1) dodgeMovement.y = -15;
		    else if (Entity_Animator.idleDirection.y >= 0.1) dodgeMovement.y = 15;
		    if (Entity_Animator.idleDirection.x <= -0.1) dodgeMovement.x = -15;
		    else if (Entity_Animator.idleDirection.x >= 0.1) dodgeMovement.x = 15;
		    */
		    dodgeMovement = new Vector2(0, 29);
		    linearController.velocity = dodgeMovement;
	    }
	    
	    
	    
	    ActionLastTapTime = Time.time;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

