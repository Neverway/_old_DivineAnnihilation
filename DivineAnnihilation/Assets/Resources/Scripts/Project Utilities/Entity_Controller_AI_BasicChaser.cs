//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Project Utility
// Purpose: Chase after the closest entity that's in a specified group
// Applied to: 
//
//=============================================================================

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="Entity_Controller_AI_BasicChaser", menuName="Neverway/ScriptableObjects/Entity/Controller/AI_BasicChaser")]
public class Entity_Controller_AI_BasicChaser : Entity_Controller
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public List<string> teamGroups;
    public List<string> enemyTeamGroups;
    [SerializeField] private float stoppingDistance = 1.5f;
    [SerializeField] private float awarenessDistance = 8f;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 movement;
    private Entity target;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private readonly Entity_Referencer entityReferencer = new Entity_Referencer();
    
    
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
        // Find nearby enemies in range
        var inRangeEntities = entityReferencer.GetEntities(
            _withinGroups:enemyTeamGroups, 
            _withinDistance:awarenessDistance, 
            _fromPosition:entity.transform.position);
        // Target the closest
        target = entityReferencer.FindClosestEntity(entity, inRangeEntities);
        
        if (target)
        {
            // Move towards the target
            if (Vector2.Distance(entity.transform.position, target.transform.position) > stoppingDistance)
            {
                Vector2 direction = (target.transform.position - entity.transform.position).normalized;
                movement = direction * entity.currentMovementSpeed;
            }
            // Stop and attack when in range of the target
            else
            {
                movement = new Vector2(0, 0);
                entity.GetComponent<Entity_Inventory>().UseItem();
            }
        }
        else movement = new Vector2(0, 0);

        // Set entity movement
        entity.SetMovement(movement);
    }
}

