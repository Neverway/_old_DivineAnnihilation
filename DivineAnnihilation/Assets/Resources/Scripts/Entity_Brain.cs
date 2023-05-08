//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose:
// Applied to: 
//
//=============================================================================

using UnityEngine;

//[CreateAssetMenu(fileName="Entity_Brain", menuName="Neverway/ScriptableObjects/Entity_Brain")]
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

