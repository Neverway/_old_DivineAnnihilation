//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Trigger_Force : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float force;
    public float effectDuration;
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

    private IEnumerator RemoveEffect(GameObject _entity, Linear_Controller_2D _linearController2D)
    {
        yield return new WaitForSeconds(effectDuration);
        targetEntities.Remove(_entity);
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void AddForce(GameObject _entity)
    {
        if (targetEntities.Contains(_entity)) return;
        targetEntities.Add(_entity);
        var linearController2D = _entity.AddComponent<Linear_Controller_2D>();
        var wielder = transform.parent.gameObject.transform.parent.gameObject;
        var forceDirection = new Vector2(
            Mathf.Clamp((wielder.transform.position.x - _entity.transform.position.x)*-1, -1, 1),
            Mathf.Clamp((wielder.transform.position.y - _entity.transform.position.y)*-1, -1, 1));
        
        print("x:" + forceDirection.x + " | y:" + forceDirection.y);
        linearController2D.velocity = forceDirection;
        linearController2D.speed = force;
        Destroy(linearController2D, effectDuration);
        StartCoroutine(RemoveEffect(_entity, linearController2D));
        /*
        // Add force (forward)
        _entity.GetComponent<Rigidbody2D>().AddRelativeForce(transform.forward*force.z, ForceMode2D.Force);
        // Add force (up)
        _entity.GetComponent<Rigidbody2D>().AddRelativeForce(transform.up*force.y, ForceMode2D.Force);
        // Add force (right)
        _entity.GetComponent<Rigidbody2D>().AddRelativeForce(transform.right*force.x, ForceMode2D.Force);
        */
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

