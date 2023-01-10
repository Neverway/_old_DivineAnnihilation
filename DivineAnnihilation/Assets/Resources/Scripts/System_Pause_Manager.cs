using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class System_Pause_Manager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PausePlayer()
    {
        GameObject.FindWithTag("Ent_Player").GetComponent<Entity_Player_Input>().enabled = false;
    }

    public void UnpausePlayer()
    {
        GameObject.FindWithTag("Ent_Player").GetComponent<Entity_Player_Input>().enabled = true;
    }
}
