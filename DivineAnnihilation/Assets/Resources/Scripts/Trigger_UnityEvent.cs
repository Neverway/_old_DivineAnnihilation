//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Trigger_UnityEvent : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private UnityEvent OnActivated;
    [SerializeField] private UnityEvent OnEnter;
    [SerializeField] private UnityEvent OnExit;
    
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
	    menuManager = FindObjectOfType<System_MenuManager>();
    }

    private void Update()
    {
	    if (!inTrigger || activated) return;
	    
	    // Triggered via activation
	    if (Input.GetButtonDown("Interact") && !eventTrigger && !menuManager.menuOpen)
	    {
		    OnActivated.Invoke();
	    }
	    
	    // Triggered via event
	    else if (eventTrigger && !eventTriggered)
	    {
		    OnActivated.Invoke();
		    eventTriggered = true;
	    }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (!other.CompareTag("Ent_Player")) return;
	    OnEnter.Invoke();
	    inTrigger = true;
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
	    if (!other.CompareTag("Ent_Player")) return;
	    OnExit.Invoke();
	    inTrigger = false;
	    if (eventTrigger)
		    eventTriggered = false;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void Reactivate()
    {
	    StartCoroutine(ReactivationDelay());
    }
}

