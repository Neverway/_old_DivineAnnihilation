//========== Neverway 2023 Project Script | Written by Unknown Dev ============
// 
// Type: 
// Purpose: 
// Applied to: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Image_TransitionFadester : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float fadeDuration = 1f;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private float fadeStartTime;
    private bool isFading = false;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    public Image image;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void FadeIn()
    {
        // Check if already fading
        if (isFading) return;

        // Set the initial alpha value to fully opaque
        image.color = new Color(image.color.r, image.color.g, image.color.b, 1f);

        // Store the start time of the fade-out effect
        fadeStartTime = Time.time;
        isFading = true;

        // Start the fade-out coroutine
        StartCoroutine(Fade(false));
    }
    
    public void FadeOut()
    {
        // Check if already fading
        if (isFading) return;

        // Set the initial alpha value to fully opaque
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);

        // Store the start time of the fade-out effect
        fadeStartTime = Time.time;
        isFading = true;

        // Start the fade-out coroutine
        StartCoroutine(Fade(true));
    }

    private IEnumerator Fade(bool fadeout)
    {
        // Calculate the normalized progress of the fade-out (0 to 1)
        float normalizedTime = 0f;

        while (normalizedTime <= 1f)
        {
            // Calculate the elapsed time since the fade-out started
            float timeSinceStart = Time.time - fadeStartTime;

            // Calculate the normalized progress of the fade-out (0 to 1)
            normalizedTime = Mathf.Clamp01(timeSinceStart / fadeDuration);

            // Calculate the new alpha value using inverse lerp
            var targetAlpha = 0f;
            if (fadeout)
            {
                targetAlpha = Mathf.Lerp(0f, 1f, normalizedTime);
            }
            else
            {
                targetAlpha = Mathf.Lerp(1f, 0f, normalizedTime);
            }

            // Update the image's color with the new alpha value
            image.color = new Color(image.color.r, image.color.g, image.color.b, targetAlpha);

            yield return null;
        }

        // Fade-out is complete
        isFading = false;
    }
}

