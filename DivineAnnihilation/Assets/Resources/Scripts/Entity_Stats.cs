//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Entity_Stats : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("Always use a unique ID for every new entity, this value is used to store and retrieve the entity stats")]
    public int uniqueEntityID = 0;
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public float invulnerabilityDuration = 0f;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool invulnerable;
    private float currentInvulnerabilityDuration;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    currentHealth = PlayerPrefs.GetFloat("ent_"+uniqueEntityID+"_currentHealth", maxHealth);
    }

    private void Update()
    {
	    if (currentHealth <= 0) Die();
	    else PlayerPrefs.SetFloat("ent_"+uniqueEntityID+"_currentHealth", currentHealth);
    }

    private IEnumerator Invulnerability()
    {
	    invulnerable = true;
	    yield return new WaitForSeconds(invulnerabilityDuration);
	    invulnerable = false;
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void Die()
    {
	    PlayerPrefs.SetFloat("ent_"+uniqueEntityID+"_currentHealth", maxHealth);
	    if (gameObject.CompareTag("Ent_Player"))
	    {
		    SceneManager.LoadScene("GameOver");
	    } 
	    else if (gameObject.CompareTag("Ent_Party"))
	    {
		    Debug.Log("Party member '" + gameObject.name + "' is critically injured!");
	    }
	    else if (gameObject.CompareTag("Ent_Hostile"))
	    {
		    Destroy(gameObject);
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void ModifyHealthValue(float _amount)
    {
	    if (_amount > 0)
	    {
		    // Entity is being healed
		    if ((currentHealth + _amount) > maxHealth) currentHealth = maxHealth;
		    else currentHealth += _amount;
	    }
	    else if (_amount < 0 && !invulnerable)
	    {
		    // Entity is being hurt
		    if ((currentHealth + _amount) < 0) currentHealth = 0;
		    else currentHealth += _amount;
		    // Play hurt animation
		    if (GetComponent<Entity_Animator>()) GetComponent<Entity_Animator>().Play("Hurt");
		    StartCoroutine(Invulnerability());
	    }
    }
}

