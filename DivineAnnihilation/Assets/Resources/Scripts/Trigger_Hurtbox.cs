//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections.Generic;
using UnityEngine;

public class Trigger_Hurtbox : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float damageAmount;
    public float triggerLifetime;
    public bool destroyOnActivated;
    public bool onlyAffectsFootColliders;
    public float lifetimeOnActivated;
    public string[] effectsEntitiesOnTag;


    //=-----------------=
    // Private Variables
    //=-----------------=
    public List<GameObject> targetEntities;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        if (triggerLifetime > 0) Destroy(gameObject, triggerLifetime);
    }

    private void Update()
    {
        foreach (var entity in targetEntities)
        {
            entity.GetComponent<Entity_Stats>().ModifyHealthValue(-damageAmount);
        }
        if (!destroyOnActivated) return;
        Destroy(gameObject, lifetimeOnActivated);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!onlyAffectsFootColliders)
        {
            if (!other.CompareTag("Ent_Hitbox")) return;
            var entity = other.transform.parent.gameObject;
            for (int i = 0; i < effectsEntitiesOnTag.Length; i++)
            {
                if (entity.CompareTag(effectsEntitiesOnTag[i])) targetEntities.Add(entity.gameObject);
            }
        }
        else
        {
            for (int i = 0; i < effectsEntitiesOnTag.Length; i++)
            {
                if (other.CompareTag(effectsEntitiesOnTag[i])) targetEntities.Add(other.gameObject);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!onlyAffectsFootColliders)
        {
            if (!other.CompareTag("Ent_Hitbox")) return;
            var entity = other.transform.parent.gameObject;
            for (int i = 0; i < effectsEntitiesOnTag.Length; i++)
            {
                if (entity.CompareTag(effectsEntitiesOnTag[i])) targetEntities.Remove(entity.gameObject);
            }
        }
        else
        {
            for (int i = 0; i < effectsEntitiesOnTag.Length; i++)
            {
                if (other.CompareTag(effectsEntitiesOnTag[i])) targetEntities.Remove(other.gameObject);
            }
        }
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

