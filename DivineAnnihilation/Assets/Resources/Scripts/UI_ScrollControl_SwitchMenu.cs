//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UI_ScrollControl_SwitchMenu : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("If true, the left and right keys are used to navigate the menu instead of the up and down keys")]
    [SerializeField] private bool horizontalScrolling;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private UI_ScrollControl_Text previousMenu;
    [SerializeField] private UI_ScrollControl_Text nextMenu;
    [SerializeField] private UnityEvent OnSwitchPrevious;
    [SerializeField] private UnityEvent OnSwitchNext;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    
    private void Start()
    {
	
    }

    private void Update()
    {
		IndexControl();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    // Control scrolling through the menu and firing onHover events
    private void IndexControl()
    {
	    // Scroll up and down through the menu
	    if (!horizontalScrolling)
		{
			if (Input.GetButton("MoveUp") && previousMenu)
			{
				var currentMenu = gameObject.GetComponent<UI_ScrollControl_Text>();
				previousMenu.enabled = true;
				previousMenu.SetScrollIndex(currentMenu.GetScrollIndex());
				currentMenu.SetToDeselected();
				currentMenu.enabled = false;
				OnSwitchPrevious.Invoke();
			}
			else if (Input.GetButton("MoveDown") && nextMenu)
			{
				var currentMenu = gameObject.GetComponent<UI_ScrollControl_Text>();
				nextMenu.enabled = true;
				nextMenu.SetScrollIndex(currentMenu.GetScrollIndex());
				currentMenu.SetToDeselected();
				currentMenu.enabled = false;
				OnSwitchNext.Invoke();
			}
		}
	    
	    // Scroll left and right through the menu
		else
		{
			if (Input.GetButton("MoveLeft") && previousMenu)
			{
				var currentMenu = gameObject.GetComponent<UI_ScrollControl_Text>();
				previousMenu.enabled = true;
				previousMenu.SetScrollIndex(currentMenu.GetScrollIndex());
				currentMenu.SetToDeselected();
				currentMenu.enabled = false;
				OnSwitchPrevious.Invoke();
			}
			else if (Input.GetButton("MoveRight") && nextMenu)
			{
				var currentMenu = gameObject.GetComponent<UI_ScrollControl_Text>();
				nextMenu.enabled = true;
				nextMenu.SetScrollIndex(currentMenu.GetScrollIndex());
				currentMenu.SetToDeselected();
				currentMenu.enabled = false;
				OnSwitchNext.Invoke();
			}
		}
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

