//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using UnityEngine;

[CreateAssetMenu(fileName="Entity_Brain_NetPlayer", menuName="Neverway/ScriptableObjects/Entity_Brains/Entity_Brain_NetPlayer")]
public class Entity_Brain_NetPlayer : Entity_Brain
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 movement;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    public override void EntityAwake(Entity entity)
    {
        
    }
    
    public override void Think(Entity entity)
    {
        // Horizontal Movement
        
        // Vertical Movement
        
        // Sprinting
        
        // Set entity movement
        entity.SetMovement(movement);
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

