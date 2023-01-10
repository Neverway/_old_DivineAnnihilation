using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_GameOver_Actions : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            PlayerPrefs.SetInt("LoadingNewRoom", 1);
            SceneManager.LoadScene(PlayerPrefs.GetString("CurrentRoom", "Overworld"));
        }
        if (Input.GetButtonDown("Action"))
        {
            Application.Quit();
        }
    }
}
