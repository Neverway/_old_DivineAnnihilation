//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Entity_GetByBrainType))]
public class UI_Image_Healthbar : MonoBehaviour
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
	    if (entityFinder.entityTarget) GetComponent<Image>().fillAmount = entityFinder.entityTarget.currentHealth / entityFinder.entityTarget.stats.maxHealth;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

