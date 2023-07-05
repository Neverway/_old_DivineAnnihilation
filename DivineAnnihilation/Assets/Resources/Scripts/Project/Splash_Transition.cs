//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: 
// Purpose: 
// Applied to: 
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Splash_Transition : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float splashDuration;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        StartCoroutine(SplashScreen());
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator SplashScreen()
    {
        yield return new WaitForSeconds(splashDuration);
        // Load the scene without the scene manager
        // (This is done to avoid the loading screen, and there should be no conflicts since these scenes are not data dependent)
        SceneManager.LoadScene("Title");
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}

