//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Shelf_Action : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Range(0, 2)] [SerializeField] private int currentAction;


    //=-----------------=
    // Private Variables
    //=-----------------=
    [SerializeField] private bool actionSelectorActive;
    private Color inactive = new Color(1,1,1,0.2f);
    private Color active = new Color(1,1,1,1);
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private Image[] actionIcons;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	
    }

    private void Update()
    {
	    SelectActionInput();
	    SetIconColors();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void SelectActionInput()
    {
	    if (!actionSelectorActive) return;
	    if (Input.GetButtonDown("L"))
	    {
		    if (currentAction - 1 < 0) currentAction = 2;
		    else currentAction--;
	    }
	    if (Input.GetButtonDown("R"))
	    {
		    if (currentAction + 1 > 2) currentAction = 0;
		    else currentAction++;
	    }
    }
    private void SetIconColors()
    {
	    foreach (var actionIcon in actionIcons) actionIcon.color = inactive;
	    if (!actionSelectorActive) return;
	    actionIcons[currentAction].color = active;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

