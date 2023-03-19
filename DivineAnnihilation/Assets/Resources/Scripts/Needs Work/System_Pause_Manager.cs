//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;

public class System_Pause_Manager : MonoBehaviour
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
    private GameObject player;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void PausePlayer()
    {
        player = GameObject.FindWithTag("Ent_Player");
        if (!player) return;
        player.GetComponent<Entity_Player_Input>().enabled = false;
        player.GetComponent<Entity_Movement>().moveDirection = new Vector2(0, 0);
    }

    public void UnpausePlayer()
    {
        player = GameObject.FindWithTag("Ent_Player");
        if (!player) return;
        player.GetComponent<Entity_Player_Input>().enabled = true;
    }
}
