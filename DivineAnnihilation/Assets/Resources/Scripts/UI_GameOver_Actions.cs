//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_GameOver_Actions : MonoBehaviour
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


    //=-----------------=
    // Mono Functions
    //=-----------------=
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            PlayerPrefs.SetInt("LoadingNewRoom", 1);
            SceneManager.LoadScene(PlayerPrefs.GetString("CurrentRoom", "DEV_TestAll"));
        }
        if (Input.GetButtonDown("Action"))
        {
            Application.Quit();
        }
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}
