//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Output the frames per second to a TMP_Text component, this is used
//	for displaying the FPS counter value when selected in the options menu
// Applied to: The FPS counter UI element
//
//=============================================================================

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Debug_FPS : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private const float updateRate = 1f;
    private float time;
    private float frameCount;
    private bool active;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private TMP_Text fpsCounterText;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Update()
    {
	    if (!active) return;
	    time += Time.deltaTime;
	    frameCount++;
	    if (!(time >= updateRate)) return;
	    var frameRate = Mathf.RoundToInt(frameCount / time);
	    fpsCounterText.text = frameRate + " FPS";
	    time -= updateRate;
	    frameCount = 0;
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void ShowFPSCounter(int _value)
    {
	    if (_value == 0)
	    {
		    GetComponent<Image>().enabled = false;
		    fpsCounterText.gameObject.SetActive(false);
		    active = false;
	    }
	    else
	    {
		    GetComponent<Image>().enabled = true;
		    fpsCounterText.gameObject.SetActive(true);
		    active = true;
	    }
    }
}

