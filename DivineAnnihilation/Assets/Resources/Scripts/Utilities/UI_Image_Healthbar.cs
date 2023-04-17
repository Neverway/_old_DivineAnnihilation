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

public class UI_Image_Healthbar : MonoBehaviour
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
	    if (targetEntity) GetComponent<Image>().fillAmount = targetEntity.currentHealth / targetEntity.stats.maxHealth;
	    else GetComponent<Image>().fillAmount = 0;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

