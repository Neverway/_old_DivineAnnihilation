//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using UnityEngine;

[RequireComponent(typeof(Linear_Controller_2D))]
public class Entity_Player_Controller : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Linear_Controller_2D linearController;
    private Animator animator;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    linearController = GetComponent<Linear_Controller_2D>();
	    animator = gameObject.GetComponent<Animator>();
    }

    private void Update()
    {
		UserInput();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void UserInput()
    {
	    // Horizontal
	    if (Input.GetButton("MoveLeft") || Input.GetAxisRaw("MoveLeft") >= 0.01f) linearController.velocity.x = -linearController.speed;
	    else if (Input.GetButton("MoveRight") || Input.GetAxisRaw("MoveRight") >= 0.01f) linearController.velocity.x = linearController.speed;
	    else linearController.velocity.x = 0;
	    
	    // Vertical
	    if (Input.GetButton("MoveUp") || Input.GetAxisRaw("MoveUp") >= 0.01f) linearController.velocity.y = linearController.speed;
	    else if (Input.GetButton("MoveDown") || Input.GetAxisRaw("MoveDown") >= 0.01f) linearController.velocity.y = -linearController.speed;
	    else linearController.velocity.y = 0;
	    
	    // Sprinting
	    if (Input.GetButton("Action")) linearController.speed = sprintSpeed;
	    else if (Input.GetButtonUp("Action")) linearController.speed = walkSpeed;
	    
	    // Animations
	    if (!animator) return;
	    animator.SetFloat("MoveX", linearController.velocity.x);
	    animator.SetFloat("MoveY", linearController.velocity.y);
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

