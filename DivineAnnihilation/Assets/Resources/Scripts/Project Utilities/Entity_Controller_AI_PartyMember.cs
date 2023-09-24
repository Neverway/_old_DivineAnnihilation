//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Project Utility
// Purpose: Chase after the closest entity that's in a specified group
// Applied to: 
//
//=============================================================================

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="Entity_Controller_AI_PartyMember", menuName="Neverway/ScriptableObjects/Entity/Controller/AI_PartyMember")]
public class Entity_Controller_AI_PartyMember : Entity_Controller
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public List<string> teamGroups;
    public List<string> enemyTeamGroups;
    [SerializeField] private float stoppingDistance = 2f;
    [SerializeField] private float slowdownDistance = 3f;
    [SerializeField] private float awarenessDistance = 8f;
    [SerializeField] private float maximumWanderDistance = 15f;
    [SerializeField] private float teleportToPartyDistance = 25f;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 movement;
    private Entity enemyTarget;
    private Entity partyTarget;
    
    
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
        // Find next member in party
        partyTarget = entityReferencer.GetNextMemberInParty(teamGroups, entity);
        // Find nearby enemies in range
        var inRangeEnemies = entityReferencer.GetEntities(
            _withinGroups:enemyTeamGroups, 
            _withinDistance:awarenessDistance, 
            _fromPosition:entity.transform.position);
        // Target the closest
        enemyTarget = entityReferencer.FindClosestEntity(entity, inRangeEnemies);
        
        if (enemyTarget && Vector2.Distance(entity.transform.position, partyTarget.transform.position) < maximumWanderDistance)
        {
            // Move towards the target
            if (Vector2.Distance(entity.transform.position, enemyTarget.transform.position) > stoppingDistance)
            {
                Vector2 direction = (enemyTarget.transform.position - entity.transform.position).normalized;
                movement = direction * entity.currentMovementSpeed;
            }
            // Stop and attack when in range of the target
            else
            {
                movement = new Vector2(0, 0);
                entity.GetComponent<Entity_Inventory>().UseItem();
            }
        }
        else if (partyTarget)
        {
            var distance = Vector2.Distance(entity.transform.position, partyTarget.transform.position);
            // Move towards the next party member
            if (distance > stoppingDistance)
            {
                if (distance > slowdownDistance) entity.SetSprinting(true);
                else entity.SetSprinting(false);
                Vector2 direction = (partyTarget.transform.position - entity.transform.position).normalized;
                movement = direction * entity.currentMovementSpeed;
            }
            // Stop when in range of the target
            else
            {
                movement = new Vector2(0, 0);
            }
        }
        else
        {
                movement = new Vector2(0, 0);
        }

        if (Vector2.Distance(entity.transform.position, partyTarget.transform.position) >= teleportToPartyDistance)
        {
            entity.transform.position = partyTarget.transform.position;
        }

        // Set entity movement
        entity.SetMovement(movement);
    }
}

