//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Sprite_FadeOut : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float speed;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    public SpriteRenderer targetSprite;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        StartCoroutine(FadeOut());
    }

    private void Update()
    {
        
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    public IEnumerator FadeOut()
    {
        while (targetSprite.color.a < 1)
        {
            var spriteColor = targetSprite.color;
         
            var fadeAmount = spriteColor.a + (speed * Time.deltaTime);
           
            
            spriteColor = new Color(spriteColor.r, spriteColor.g, spriteColor.b, fadeAmount);
            targetSprite.color = spriteColor;
         
            yield return null;
        }
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}