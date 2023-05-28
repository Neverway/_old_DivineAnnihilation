//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: 
// Applied to: 
//
//=============================================================================

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UI_Menu : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("If enabled, the menu will remain open when the 'close' menu input action is pressed")]
    [SerializeField] private bool disableCloseMenuAction;
    [Tooltip("If enabled, the menu will activate on Awake")]
    [SerializeField] private bool activateOnStart;
    //[Tooltip("The input action that opens the menu (Only works if 'targetMenuContainer' is not null and different from this GameObject)")]
    //[SerializeField] private InputAction openMenuButton;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private UnityEvent OnMenuApply;
    [SerializeField] private UnityEvent OnMenuOpen;
    [SerializeField] private UnityEvent OnMenuClose;
    [SerializeField] private GameObject targetMenuContainer;
    [SerializeField] private GameObject selectedButtonWhenOpened;
    private Input_Actions.MenuActions action;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    action = new Input_Actions().Menu;
	    action.Enable();
	    if (activateOnStart) OpenMenu();
    }

    private void Update()
    {
	    if (action.Apply.IsPressed()) { OnMenuApply.Invoke(); }
	    if (action.Close.IsPressed() && !disableCloseMenuAction) { CloseMenu(); }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void OpenMenu()
    {   
	    if (targetMenuContainer) targetMenuContainer.SetActive(true);
	    EventSystem.current.SetSelectedGameObject(selectedButtonWhenOpened);
	    OnMenuOpen.Invoke();    
    }
    
    public void CloseMenu()
    {
	    // If the target menu container has not been selected, use the current object as the target
	    if (!targetMenuContainer) targetMenuContainer = gameObject;   
	    targetMenuContainer.SetActive(false);
	    EventSystem.current.SetSelectedGameObject(null);
	    OnMenuClose.Invoke();
    }
}

