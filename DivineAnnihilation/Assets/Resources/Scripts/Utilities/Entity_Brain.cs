//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: The brain is how an entity is controlled, this script acts as the
//  base class that all other brain types inherit/override from
// Applied to: This is inherited from, so it's not applied to anything, only
//  referenced
//
//=============================================================================

using UnityEngine;

public abstract class Entity_Brain : ScriptableObject
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public abstract void EntityAwake(Entity entity);
    public abstract void Think(Entity entity);


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}

