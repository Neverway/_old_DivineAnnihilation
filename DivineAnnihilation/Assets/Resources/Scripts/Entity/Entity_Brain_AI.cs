//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="Entity_Brain_AI", menuName="Neverway/ScriptableObjects/Entity_Brains/Entity_Brain_AI")]
public class Entity_Brain_AI : Entity_Brain
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public List<string> targetedEntityGroups;
    [SerializeField] private float stoppingDistance = 1.5f;
    [SerializeField] private float awarnessDistance = 8f;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 movement;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    public Transform target;
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public override void EntityAwake(Entity entity)
    {
        
    }
    
    public override void Think(Entity entity)
    {
        // Find target
        
        // Move towards the target
        /*
        if (Vector2.Distance(entity.transform.position, target.position) > stoppingDistance)
        {
            movement = Vector2.MoveTowards(entity.transform.position, target.position, entity.currentspeed);
        }*/

        // Set entity movement
        entity.SetMovement(movement);
    }
}

