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

public class UI_Inventory_ActionMenu : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private Vector3[] actionMenuPositions;
    [SerializeField] private UnityEvent OnOpenMenu;
    [SerializeField] private UnityEvent OnCloseMenu;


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
	
    }

    private void Update()
    {
	
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void OpenActionMenu(int _currentSelectedSlot)
    {
	    gameObject.transform.GetChild(0).gameObject.transform.localPosition = actionMenuPositions[_currentSelectedSlot];
	    gameObject.transform.GetChild(0).gameObject.SetActive(true);
	    OnOpenMenu.Invoke();
    }
    
    public void CloseActionMenu()
    {
	    gameObject.transform.GetChild(0).gameObject.SetActive(false);
	    OnCloseMenu.Invoke();
    }
    
    public void ActionEquip()
    {
    }
    
    public void ActionInspect()
    {
    }
    
    public void ActionSwap()
    {
    }
    
    public void ActionDiscard()
    {
    }
}

