//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Entity_Stats : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("Always use a unique ID for every new entity, this value is used to store and retrieve the entity stats")]
    public string uniqueEntityID;
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public float invulnerabilityDuration = 0f;
    public bool usePersistentEntityData = true;
    public bool debugEntityCantDie;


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
	    if (usePersistentEntityData) currentHealth = PlayerPrefs.GetFloat("ent_"+uniqueEntityID+"_currentHealth", maxHealth);
	    // This is for resetting the players health if they just reloaded from the game over screen
	    if (currentHealth == 0 && gameObject.CompareTag("Ent_Player")) currentHealth = maxHealth;
    }

    private void Update()
    {
	    if (currentHealth <= 0) Die();
	    if (usePersistentEntityData) PlayerPrefs.SetFloat("ent_"+uniqueEntityID+"_currentHealth", currentHealth);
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
	    if (gameObject.CompareTag("Ent_Player"))
	    {
		    if (debugEntityCantDie) return;
		    SceneManager.LoadScene("GameOver");
		    PlayerPrefs.SetFloat("ent_"+uniqueEntityID+"_currentHealth", maxHealth);
	    } 
	    else if (gameObject.CompareTag("Ent_Party"))
	    {
		    if (debugEntityCantDie) return;
		    //Debug.Log("Party member '" + gameObject.name + "' is critically injured!");
	    }
	    else if (gameObject.CompareTag("Ent_Hostile"))
	    {
		    if (debugEntityCantDie) return;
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

