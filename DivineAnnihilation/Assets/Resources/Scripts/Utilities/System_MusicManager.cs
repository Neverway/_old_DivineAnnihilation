//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Smoothly transition from one song to another, or fade a song out
// Applied to: The persistent system manager
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class System_MusicManager : MonoBehaviour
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
    [SerializeField] private AudioSource primaryChannel;
    [SerializeField] private AudioSource secondaryChannel;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    primaryChannel.Play();
	    secondaryChannel.Play();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    public float fadeDuration = 1f;

    private float initialVolume;
    private bool isFading;
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void SetPrimaryChannel(AudioClip _audioClip)
    {
	    primaryChannel.clip = _audioClip;
    }
    
    public void SetSecondaryChannel(AudioClip _audioClip)
    {
	    secondaryChannel.clip = _audioClip;
    }

    public void FadeInPrimary()
    {
	    if (isFading) return;

	    initialVolume = primaryChannel.volume;
	    StartCoroutine(Fade(1));
    }

    // Insert Fadeout: Underground joke here
    public void FadeoutPrimary()
    {
	    if (isFading) return;

	    initialVolume = primaryChannel.volume;
	    StartCoroutine(Fade(0));
    }

    public void ResetChannels()
    {
	    primaryChannel.Play();
	    secondaryChannel.Play();
    }

    private IEnumerator Fade(float _targetVolume)
    {
	    isFading = true;
	    float timer = 0f;

	    while (timer < fadeDuration)
	    {
		    timer += Time.deltaTime;
		    float progress = timer / fadeDuration;

		    primaryChannel.volume = Mathf.Lerp(initialVolume, _targetVolume, progress);
		    yield return null;
	    }

	    primaryChannel.volume = _targetVolume;
	    isFading = false;
    }
}

