//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System;
using UnityEngine;

public class Camera_FollowEntityByBrain : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Entity_Brain targetBrain;
    [SerializeField] private Vector2 offset;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Transform entityTarget;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Update()
    {
	    if (entityTarget) transform.position = new Vector3(entityTarget.position.x+offset.x, entityTarget.position.y+offset.y, transform.position.z);
	    foreach (var entity in FindObjectsOfType<Entity>()) { if (entity.brain != targetBrain) continue; entityTarget = entity.transform; return; }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

