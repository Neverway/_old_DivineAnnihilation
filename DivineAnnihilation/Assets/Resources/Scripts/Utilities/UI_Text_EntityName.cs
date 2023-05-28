//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Show the character name of a specified entity, or the player controlled
//	entity if none is specified
// Applied to: A UI text element that you want an entities name to appear on
//
//=============================================================================

using TMPro;
using UnityEngine;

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
    private readonly Entity_Referencer entityReferencer = new Entity_Referencer();
    [SerializeField] private Entity targetEntity;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Update()
    {
	    // Find the local player controlled entity if a target has not been specified
	    if (!targetEntity) targetEntity = entityReferencer.GetPlayerEntity();
		
	    // Update entity name
	    GetComponent<TMP_Text>().text = targetEntity ? targetEntity.stats.characterName : "---";
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

