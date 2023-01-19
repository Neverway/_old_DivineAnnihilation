//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose:
//            Store the information on if a "pausing menu" is open
// Applied to:
//            The root of any menu object that should pause the game when
//          "open" (active)
// Notes: 
//            The result of this data is handled by System_MenuManager
//
//=============================================================================

using UnityEngine;

public class Menu_Pausing : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    public bool active;


    //=-----------------=
    // Private variables
    //=-----------------=


    //=-----------------=
    // Reference variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=


    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    public void SetMenuOpen(bool _value)
    {
        active = _value;
    }
}