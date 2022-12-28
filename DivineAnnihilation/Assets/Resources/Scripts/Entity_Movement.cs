//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using UnityEngine;

[RequireComponent(typeof(Linear_Controller_2D))]
public class Entity_Movement : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 7f;
    [SerializeField] private Vector2 moveDirection;
    //[SerializeField] private Vector2 faceDirection;
    //[SerializeField] private bool linkFacingToMovement;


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
	    linearController.speed = walkSpeed;
    }

    private void Update()
    {
	    linearController.velocity = moveDirection;
	    //if (linkFacingToMovement) faceDirection = moveDirection;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

