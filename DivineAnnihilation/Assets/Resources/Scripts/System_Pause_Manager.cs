using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class System_Pause_Manager : MonoBehaviour
{
    private GameObject player;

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
