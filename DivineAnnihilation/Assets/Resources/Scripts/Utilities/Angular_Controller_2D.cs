//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System.Collections;
using UnityEngine;

public class Angular_Controller_2D : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float duration;
    public Vector3 startingRotation;
    public Vector3 endingRotation;
    public bool repeating;
    public bool invertDirection;
    

    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool rotating;
    
    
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
        if (!rotating) StartCoroutine(Rotate90());
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private IEnumerator Rotate90()
    {
        rotating = true;
        float timeElapsed = 0;
        Quaternion startRotation = transform.localRotation * Quaternion.Euler(startingRotation.x, startingRotation.y, startingRotation.z);
        Quaternion targetRotation = transform.localRotation * Quaternion.Euler(endingRotation.x, endingRotation.y, endingRotation.z);
        while (timeElapsed < duration)
        {
            if (!invertDirection) transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, timeElapsed / duration);
            else transform.localRotation = Quaternion.Slerp(targetRotation, startRotation, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        if (!invertDirection) transform.localRotation = targetRotation;
        else transform.localRotation = startRotation;
        if (repeating) rotating = false;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}