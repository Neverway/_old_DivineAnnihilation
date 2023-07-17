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
using UnityEngine.Serialization;
using UnityEngine.UIElements;

public class Title_Opening : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float openingDuration;
    [SerializeField] private float repeatCutsceneDelay;
    public bool openingEnabled;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool cutsceneActive;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private UI_Menu startMenu;
    [SerializeField] private UI_Menu titleMenu;
    [SerializeField] private Animator animator;
    private Input_Actions.MenuActions action;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        StartOpening();
        action = new Input_Actions().Menu;
        action.Enable();
    }

    private void Update()
    {
        if (!openingEnabled) return;
        if (action.Interact.WasPressedThisFrame() || action.Close.WasPressedThisFrame() || action.Apply.WasPressedThisFrame())
        {
            if (cutsceneActive)
            {
                OpenStartScreen();
            }
            else if (!cutsceneActive)
            {
                StopCoroutine(WaitForCutscene());
                StopCoroutine(WaitToReplayCutscene());
                startMenu.CloseMenu();
                titleMenu.OpenMenu();
                openingEnabled = false;
            }
        }
    }


    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void StartOpening()
    {
        if (!openingEnabled) return;
        Debug.Log("StartOpening");
        // Fade from black
        FindObjectOfType<UI_Image_TransitionFadester>().FadeIn();
        // Open cutscene, close start screen
        transform.GetChild(0).gameObject.SetActive(true);
        startMenu.CloseMenu();
        cutsceneActive = true;
        // Start the cutscene
        animator.Play("Opening");
        // Start the textbox
        GetComponent<Trigger_Textbox>().Activate();
        // Once cutscene finishes:
        StartCoroutine(WaitForCutscene());
    }

    private void OpenStartScreen()
    {
        if (!openingEnabled) return;
        Debug.Log("OpenStartScreen");
        
        // Close cutscene, open start screen
        FindObjectOfType<Menu_Textbox>().ForceClose();
        transform.GetChild(0).gameObject.SetActive(false);
        startMenu.OpenMenu();
        cutsceneActive = false;
        // Wait for specified duration
        StartCoroutine(WaitToReplayCutscene());
    }

    private IEnumerator WaitForCutscene()
    {
        Debug.Log("WaitForCutscene");
        yield return new WaitForSeconds(openingDuration);
        OpenStartScreen();
    }

    private IEnumerator WaitToReplayCutscene()
    {
        Debug.Log("WaitToReplayCutscene");
        yield return new WaitForSeconds(repeatCutsceneDelay);
        StartOpening();
    }

    //=-----------------=
    // External Functions
    //=-----------------=
    public void ReenableStartScreen()
    {
        openingEnabled = true;
    }
}

