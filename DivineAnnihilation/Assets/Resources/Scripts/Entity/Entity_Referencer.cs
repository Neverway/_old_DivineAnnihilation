//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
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
    public List<Entity> GetEntitiesInGroup(List<string> _groups, bool _includeInactiveEntities)
    {
        List<Entity> entities = new List<Entity>();
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            foreach (var group in _groups)
            {
                if (entity.stats.entityGroups.Contains(group) && !entities.Contains(entity)) entities.Add(entity);
            }
        }

        return entities;
    }
    
    public List<Entity> GetEntitiesInGroupWithinRange(List<string> _groups, bool _includeInactiveEntities, Vector3 _origin, float _maximumDistance)
    {
        List<Entity> entities = new List<Entity>();
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            foreach (var group in _groups)
            {
                if (entity.stats.entityGroups.Contains(group) && !entities.Contains(entity) && Vector3.Distance(_origin, entity.transform.position) <= _maximumDistance)
                {
                    entities.Add(entity);
                }
            }
        }

        return entities;
    }
    
    public Entity GetEntityWithBrainType(Entity_Brain _targetBrainType, bool _includeInactiveEntities)
    {
        Entity targetEntity = null;
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            if (entity.brain == _targetBrainType) return entity;
        }

        return targetEntity;
    }
    
    public Entity GetEntityWithBrainType(Entity_Brain _targetBrainType, bool _includeInactiveEntities, bool onlyGetLocal)
    {
        Entity targetEntity = null;
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            var netEnt = entity.GetComponent<NetworkObject>();
            if (entity.brain == _targetBrainType && netEnt) {
                if (netEnt.IsLocalPlayer) return entity;
            }
        }
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            if (entity.brain == _targetBrainType) return entity;
        }

        return targetEntity;
    }
}

