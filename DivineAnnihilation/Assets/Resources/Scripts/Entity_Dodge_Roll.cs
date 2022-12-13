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
    private float BLastTapTime = 0;     // The time that has passed since the last time the [B]/[Action] button was pressed
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	
    }

    private void FixedUpdate()
    {
	
    }

    private void Update()
    {
	
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

