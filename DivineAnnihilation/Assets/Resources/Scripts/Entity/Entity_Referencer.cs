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
    
    public List<Entity> GetEntitiesInGroup(List<string> _groups, bool _includeInactiveEntities, Vector3 _origin, float _maximumDistance)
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
    
    public List<Entity> GetEntitiesInGroup(List<string> _groups, bool _includeInactiveEntities, Entity_Brain _targetBrainType)
    {
        List<Entity> entities = new List<Entity>();
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            foreach (var group in _groups)
            {
                if (entity.stats.entityGroups.Contains(group) && entity.brain == _targetBrainType && !entities.Contains(entity)) entities.Add(entity);
            }
        }

        return entities;
    }
    
    public List<Entity> GetEntitiesInGroup(List<string> _groups, bool _includeInactiveEntities, Entity_Brain _targetBrainType, Vector3 _origin, float _maximumDistance)
    {
        List<Entity> entities = new List<Entity>();
        foreach (var entity in Entity.FindObjectsOfType<Entity>(_includeInactiveEntities))
        {
            foreach (var group in _groups)
            {
                if (entity.stats.entityGroups.Contains(group) && !entities.Contains(entity) && entity.brain == _targetBrainType && Vector3.Distance(_origin, entity.transform.position) <= _maximumDistance)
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
}

