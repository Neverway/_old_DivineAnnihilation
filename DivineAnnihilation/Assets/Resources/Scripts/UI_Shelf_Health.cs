//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Shelf_Health : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private bool targetIsPlayer;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private Image healthBar;
    [SerializeField] private Entity_Stats targetEntityStats;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    if (targetIsPlayer) targetEntityStats = GameObject.FindWithTag("Ent_Player").GetComponent<Entity_Stats>();
    }

    private void Update()
    {
	    healthBar.fillAmount = targetEntityStats.currentHealth / 100;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

