//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Utility
// Purpose: Provide functions for finding entities with different parameters
// Applied to: 
//
//=============================================================================

using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class Entity_Referencer
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    /// <summary>
    /// Finds the player entity with an Entity_Brain_Player attached.
    /// </summary>
    /// <param name="_includeInactive">Whether to include inactive entities in the search.</param>
    /// <returns>The player entity, or null if not found.</returns>
    public Entity GetPlayerEntity(bool _includeInactive=false)
    {
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactive))
        {
            if (entity.currentController is not Entity_Controller_Player) continue;
            var netEnt = entity.GetComponent<NetworkObject>();
            if (netEnt && netEnt.IsLocalPlayer) return entity;
            if (!netEnt) return entity;
        }
        
        return null;
    }
    
    /// <summary>
    /// Finds all active entities within a certain distance and/or group(s) from a specified position.
    /// </summary>
    /// <param name="_withinGroups">The list of group names to include. If null, all groups are included.</param>
    /// <param name="_withinDistance">The maximum distance to include. If zero, distance is ignored.</param>
    /// <param name="_fromPosition">The position to measure distance from. If null, the transform position is used.</param>
    /// <param name="_includeInactive">Whether to include inactive entities in the results.</param>
    /// <returns>The list of entities that meet the specified criteria.</returns>
    public List<Entity> GetEntities(List<string> _withinGroups=null, float _withinDistance=0, Vector3? _fromPosition=default, bool _includeInactive=false)
    {
        // Clear return value
        var targetEntities = new List<Entity>();
        
        // For every entity
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactive))
        {
            if (_fromPosition == null) _fromPosition = entity.transform.position;

            // If using range & within range
            if (_withinDistance != 0 && Vector3.Distance(_fromPosition.Value, entity.transform.position) <= _withinDistance)
            {
                // If using groups
                if (_withinGroups != null)
                {
                    if (!targetEntities.Contains(entity) && _withinGroups.Intersect(entity.stats.teamGroups).Any()) targetEntities.Add(entity);
                }

                // If not using groups
                else if (!targetEntities.Contains(entity)) targetEntities.Add(entity);
            }

            // If not using range & using groups
            else if (_withinDistance == 0 && _withinGroups != null)
            {
                if (!targetEntities.Contains(entity) && _withinGroups.Intersect(entity.stats.teamGroups).Any()) targetEntities.Add(entity);
            }
        }

        return targetEntities;
    }
    
    public Entity FindClosestEntity(Entity _entity, List<Entity> _inRangeEntities)
    {
        Entity closestEntity = null;
        float closestDistance = float.MaxValue;
        foreach (var targetEntity in _inRangeEntities)
        {
            if (targetEntity == _entity) continue;
            float distanceToEntity = Vector3.Distance(_entity.transform.position, targetEntity.transform.position);
            if (distanceToEntity < closestDistance)
            {
                closestEntity = targetEntity;
                closestDistance = distanceToEntity;
            }
        }
        return closestEntity;
    }
    
    public Entity GetNextMemberInParty(List<string> _withinGroups, Entity _requestingEntity)
    {
        // Clear return value
        Entity targetEntity = null;
        // Clear party value
        List<Entity> partyMembers = new List<Entity>();
        var closestValue=-404;
        
        // For every entity
        foreach (var entity in Entity.FindObjectsOfType<Entity>(false))
        {
            // If in group
            if (!partyMembers.Contains(entity) && _withinGroups.Intersect(entity.stats.teamGroups).Any())
            {
                partyMembers.Add(entity);
            }
        }

        // For every party member
        foreach (var entity in partyMembers)
        {
            if (entity.stats.partyPriority >= _requestingEntity.stats.partyPriority && entity != _requestingEntity)
            {                
                // Ignore priority for first check (first check is true when closest value is set to it's default of -404) there is no significance to that number other than that it will never be used normally
                if (closestValue == -404) closestValue = entity.stats.partyPriority;
                
                
                if (entity.stats.partyPriority <= closestValue)
                {
                    closestValue = entity.stats.partyPriority;
                    targetEntity = entity;
                }
            }
        }

        return targetEntity;
    }

}

