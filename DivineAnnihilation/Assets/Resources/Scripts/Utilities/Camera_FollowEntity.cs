//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Allow the camera to track the player controlled entity
// Applied to: A camera object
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
	    // Find the local player controlled entity
	    targetEntity = entityReferencer.GetEntityWithBrainType(targetBrainType, false, true);
	    if (!targetEntity) return;
	    
	    // Update camera position
	    var targetPosition = targetEntity.transform.position;
	    transform.position = new Vector3(
		    targetPosition.x + offset.x, 
		    targetPosition.y + offset.y, 
		    transform.position.z);
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

