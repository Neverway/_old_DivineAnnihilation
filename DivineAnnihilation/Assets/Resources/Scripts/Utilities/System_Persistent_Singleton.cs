//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;

public class System_Persistent_Singleton : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private static GameObject instance;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    if (instance != null)
	    {
		    Destroy(gameObject);
		    return;
	    }
	    instance = gameObject;
	    DontDestroyOnLoad(instance);
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

