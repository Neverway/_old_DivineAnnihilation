//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Provide functions for the buttons on the pause screen for this
//  project
// Applied to: The root of the pause menu UI
//
//=============================================================================

using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(UI_Menu))]
public class Menu_Inventory : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool menuIsOpen;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Menu menu;
    private Input_Actions.Player2DActions action;
    private System_SceneLoader sceneLoader;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public void Awake()
    {
        menu = GetComponent<UI_Menu>();
        action = new Input_Actions().Player2D;
        action.Enable();
    }

    private void Update()
    {
        if (!action.Action2.WasPressedThisFrame()) return;
        if (menuIsOpen) menu.CloseMenu();
        if (!menuIsOpen) menu.OpenMenu();
        menuIsOpen = !menuIsOpen;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void CloseMenu()
    {
        menu.CloseMenu();
        menuIsOpen = false;
    }
    public void QuitToTitle(string _targetScene)
    {
        if (!sceneLoader) sceneLoader = FindObjectOfType<System_SceneLoader>();
        NetworkManager.Singleton.Shutdown();
        if (sceneLoader) sceneLoader.LoadScene(_targetScene);
    }
}