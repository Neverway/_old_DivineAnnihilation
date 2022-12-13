//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================

using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Linear_Controller_2D))]
public class Entity_Animator : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Vector2 faceDirection;
    public static Vector2 idleDirection;
    [SerializeField] private bool linkDirectionToMovement;
    

    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Animator animator;
    private Linear_Controller_2D linearController;
    


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        linearController = gameObject.GetComponent<Linear_Controller_2D>();
    }

    private void Update()
    {
        // Animations
        if (!animator) return;
        if (linkDirectionToMovement)
        {
            animator.SetFloat("MoveX", linearController.velocity.x);
            animator.SetFloat("MoveY", linearController.velocity.y);
            if (linearController.velocity.x != 0) animator.SetFloat("LastX", linearController.velocity.x);
            if (linearController.velocity.y != 0) animator.SetFloat("LastY", linearController.velocity.y);
        }
        else
        {
            animator.SetFloat("MoveX", faceDirection.x);
            animator.SetFloat("MoveY", faceDirection.y);
            animator.SetFloat("LastX", idleDirection.x);
            animator.SetFloat("LastY", idleDirection.y);
        }
    }

    private void FixedUpdate()
    {
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}