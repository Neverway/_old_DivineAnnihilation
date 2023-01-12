//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using UnityEngine;

public class UI_Inventory_Manager : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool active;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Menu_Pausing menuPausing;
    private System_MenuManager menuManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    menuPausing = GetComponent<Menu_Pausing>();
	    menuManager = FindObjectOfType<System_MenuManager>();
    }

    private void Update()
    {
	    menuPausing.active = active;

	    if (Input.GetButtonDown("Select") && !menuManager.menuOpen)
	    {
		    active = true;
		    transform.GetChild(0).gameObject.SetActive(true);
	    }
	    else if (Input.GetButtonDown("Select") && active)
	    {
		    active = false;
		    transform.GetChild(0).gameObject.SetActive(false);
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

