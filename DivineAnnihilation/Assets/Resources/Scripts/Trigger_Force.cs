//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections.Generic;
using UnityEngine;

public class Trigger_Force : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Vector3 force;
    public float triggerLifetime;
    public bool destroyOnActivated;
    public bool onlyAffectsFootColliders;
    public float lifetimeOnActivated;
    public string[] effectsEntitiesOnTag;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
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
        if (!destroyOnActivated) return;
        Destroy(gameObject, lifetimeOnActivated);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!onlyAffectsFootColliders)
        {
            if (!other.CompareTag("Ent_Hitbox")) return;
            var entity = other.transform.parent.gameObject;
            for (int i = 0; i < effectsEntitiesOnTag.Length; i++)
            {
                if (entity.CompareTag(effectsEntitiesOnTag[i])) AddForce(entity.gameObject);
            }
        }
        else
        {
            for (int i = 0; i < effectsEntitiesOnTag.Length; i++)
            {
                if (other.CompareTag(effectsEntitiesOnTag[i])) AddForce(other.gameObject);
            }
        }
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void AddForce(GameObject _entity)
    {
        print(_entity.name);
        // Add force (forward)
        _entity.GetComponent<Rigidbody2D>().AddRelativeForce(transform.forward*force.z, ForceMode2D.Force);
        // Add force (up)
        _entity.GetComponent<Rigidbody2D>().AddRelativeForce(transform.up*force.y, ForceMode2D.Force);
        // Add force (right)
        _entity.GetComponent<Rigidbody2D>().AddRelativeForce(transform.right*force.x, ForceMode2D.Force);
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

