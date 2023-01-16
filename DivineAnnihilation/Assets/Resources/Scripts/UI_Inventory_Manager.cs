//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Inventory_Manager : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool active;
    public string[] items;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Menu_Pausing menuPausing;
    private System_MenuManager menuManager;
    private System_ItemPickups itemPickups;
    [SerializeField] private Image[] itemImageTargets;
    [SerializeField] private Image[] equipImageTargets;
    [SerializeField] private TMP_Text[] itemTextTargets;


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
	    ToggleMenuInput();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void ToggleMenuInput()
    {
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

    private int GetNextOpenSlot(string _itemGroup)
    {
	    var value = 0;
	    
	    return value;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public bool CanAddItem(string _itemID)
    {
	    var value = false;
	    return value;
    }
    public void AddItem(string _itemID)
    {
	    // What group should the item fall under? (item or equipment?)
	    // What's the next empty slot
	    var slot = GetNextOpenSlot(itemPickups.GetItemGroup(_itemID));
	    // Assign icon to that slot
	    // Assign name to that slot
    }
}

