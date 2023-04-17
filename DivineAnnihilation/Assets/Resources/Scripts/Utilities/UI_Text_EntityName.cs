//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
//
//=============================================================================

using TMPro;
using UnityEngine;

public class UI_Text_EntityName : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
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
	    targetEntity = entityReferencer.GetEntityWithBrainType(targetBrainType, false);
	    if (targetEntity) GetComponent<TMP_Text>().text = targetEntity.entityName;
	    else GetComponent<TMP_Text>().text = "---";
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

