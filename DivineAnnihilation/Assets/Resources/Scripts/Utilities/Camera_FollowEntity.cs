//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
//
//=============================================================================

using UnityEngine;

[RequireComponent(typeof(Entity_GetByBrainType))]
public class Camera_FollowEntity : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Vector2 offset;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_GetByBrainType entityFinder;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    entityFinder = GetComponent<Entity_GetByBrainType>();
    }

    private void Update()
    {
        Transform entityTarget = null;
	    if (entityFinder.entityTarget) entityTarget = entityFinder.entityTarget.transform;
	    if (entityTarget) transform.position = new Vector3(entityTarget.position.x+offset.x, entityTarget.position.y+offset.y, transform.position.z);
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

