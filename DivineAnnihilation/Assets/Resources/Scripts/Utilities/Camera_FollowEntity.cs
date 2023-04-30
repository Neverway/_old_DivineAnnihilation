//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
//
//=============================================================================

using UnityEngine;

public class Camera_FollowEntity : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Vector2 offset;
    public Entity_Brain targetBrainType;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Referencer entityReferencer = new Entity_Referencer();
    private Entity targetEntity;
    

    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Update()
    {
	    targetEntity = entityReferencer.GetEntityWithBrainType(targetBrainType, false, true);
	    if (!targetEntity) return;
	    var position = targetEntity.transform.position;
	    transform.position = new Vector3(position.x+offset.x, position.y+offset.y, transform.position.z);
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

