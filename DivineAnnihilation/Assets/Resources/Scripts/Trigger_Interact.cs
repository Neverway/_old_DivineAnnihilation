//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Trigger_Interact : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private UnityEvent OnActivated;
    [SerializeField] private Textbox_Data textboxData;
    
    [Tooltip("If true, the trigger will activate when entered")]
    [SerializeField] private bool eventTrigger;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool inTrigger; // Is true if the player is in the trigger
    private bool activated; // Disables the trigger after activation, can be re-enabled by firing the Reactivate function
    private bool eventTriggered; // Keeps the event trigger from firing again until the player exits the trigger first
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private UI_Textbox_Manager textboxManager;
    private System_MenuManager menuManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private IEnumerator ReactivationDelay()
    {
	    // Re-enable the trigger after a small amount of time has passed
	    // This is so the trigger won't immediately fire again if it's a repeatable interaction
	    yield return new WaitForSeconds(0.5f);
	    activated = false;
    }
    
    private void Start()
    {
	    textboxManager = FindObjectOfType<UI_Textbox_Manager>();
	    menuManager = FindObjectOfType<System_MenuManager>();
    }

    private void Update()
    {
	    if (!inTrigger || textboxManager.active || activated) return;
	    
	    // Triggered via activation
	    if (Input.GetButtonDown("Interact") && !eventTrigger && !menuManager.menuOpen)
	    {
		    TransmitDataToTextboxManager();
	    }
	    
	    // Triggered via event
	    else if (eventTrigger && !eventTriggered)
	    {
		    eventTriggered = true;
		    TransmitDataToTextboxManager();
	    }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (!other.CompareTag("Ent_Player")) return;
	    inTrigger = true;
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
	    if (!other.CompareTag("Ent_Player")) return;
	    inTrigger = false;
	    if (eventTrigger)
		    eventTriggered = false;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void TransmitDataToTextboxManager()
    {
	    OnActivated.Invoke();
	    activated = true;
	    textboxManager.textboxData = textboxData;
	    textboxManager.StartTextbox();
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void Reactivate()
    {
	    StartCoroutine(ReactivationDelay());
    }
}

