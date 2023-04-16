//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
//
//=============================================================================

using TMPro;
using UnityEngine;

[RequireComponent(typeof(Entity_GetByBrainType))]
public class UI_Text_EntityName : MonoBehaviour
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
	    if (entityFinder.entityTarget) GetComponent<TMP_Text>().text = entityFinder.entityTarget.entityName;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

