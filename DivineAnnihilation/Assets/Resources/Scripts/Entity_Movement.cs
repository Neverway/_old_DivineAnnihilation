//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;

[RequireComponent(typeof(Linear_Controller_2D))]
public class Entity_Movement : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 7f;
    public Vector2 moveDirection;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Linear_Controller_2D linearController;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    linearController = GetComponent<Linear_Controller_2D>();
	    
	    // Set entity initial move speed to walking
	    SetMoveSpeed(walkSpeed);
    }

    private void Update()
    {
	    linearController.velocity = moveDirection;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void SetMoveSpeed(float _moveSpeed)
    {
	    linearController.speed = _moveSpeed;
    }
}

