//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
//
//=============================================================================

using UnityEngine;

public class Entity_GetByBrainType : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Entity_Brain targetBrainType;
    [Tooltip("(Optional) Only return entities with these UniqueIDs (UniqueID must be set on Entity component for this to work)")]
    public string[] targetedUniqueIDs;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    [Header("Reference Variables")]
    public Entity entityTarget;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Update()
    {
	    foreach (var entity in FindObjectsOfType<Entity>())
	    {
		    if (entity.brain == targetBrainType)
		    {
			    if (targetedUniqueIDs.Length > 0)
			    {
				    foreach (var uniqueID in targetedUniqueIDs)
				    {
					    if (entity.uniqueID == uniqueID) continue; 
					    entityTarget = entity; 
					    return;
				    }
			    }
			    else
			    {
				    entityTarget = entity; 
				    return;
			    }
		    }

		    entityTarget = null; // Remove entity target if none was found
	    }
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

