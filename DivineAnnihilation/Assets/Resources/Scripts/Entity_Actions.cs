//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using System;
using System.Collections;
using UnityEngine;

public class Entity_Actions : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private string[] effectsEntitiesOnTag;
    [SerializeField] private string weaponID;
    [SerializeField] private float TEMPweaponLifetime;
    [SerializeField] private Vector3 weaponOffset;


    //=-----------------=
    // Private Variables
    //=-----------------=
    public bool performingAction;
    private bool alternatingAttackDirection;
    public float currentDamageOutput;
    public float currentForceOutput;
    private bool invertZDepth; // Adding this to fix the weapon drawing the backface towards the camera when the entity is facing left or right
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private System_ItemPickups itemPickups;
    private GameObject weapon;
    private Trigger_Hurtbox hurtbox;
    private SpriteRenderer graphic;
    private Angular_Controller_2D angularController2D;
    private Trigger_Force forcebox;
    private GameObject chargeEffect;
    private Entity_Animator entityAnimator;
    [SerializeField] private UI_Inventory_Manager inventoryManager;
    [SerializeField] private GameObject bladedPrefab;
    [SerializeField] private GameObject bludgeoningPrefab;
    [SerializeField] private GameObject polearmPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private IEnumerator ActionDuration(float _ActionDuration)
    {
	    yield return new WaitForSeconds(_ActionDuration);
	    Destroy(weapon);
	    performingAction = false;
	    if (entityAnimator) entityAnimator.linkFacingToMovement = true;
    }

    private void Start()
    {
	    itemPickups = FindObjectOfType<System_ItemPickups>();
	    entityAnimator = GetComponent<Entity_Animator>();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private Quaternion GetDirection()
    {
	    // Added direction checker
	    entityAnimator = GetComponent<Entity_Animator>();
	    invertZDepth = false;
	    if (entityAnimator.GetFaceDirection().y > 0.1) return new Quaternion(0, 0, 0, 0);
	    if (entityAnimator.GetFaceDirection().y < -0.1) return new Quaternion(0, 0, 180, 0);
	    invertZDepth = true;
	    if (entityAnimator.GetFaceDirection().x > 0.1) return new Quaternion(90, 90, 0, 0);
	    if (entityAnimator.GetFaceDirection().x < -0.1) return new Quaternion(90, -90, 0, 0);
	    invertZDepth = false;
	    return new Quaternion(0, 0, 0, 0);
    }

    public void FixedUpdate()
    {
	    if (!performingAction) return;
	    if (currentDamageOutput < itemPickups.GetWeaponDamageMaxCharge(weaponID)) 
	    {
		    currentDamageOutput += 0.5f; // Replace with a charge rate
		    hurtbox.damageAmount = currentDamageOutput;
	    }

	    if (currentForceOutput < itemPickups.GetWeaponKnockbackForceMaxCharge(weaponID))
	    {
		    currentForceOutput += 0.8f; // Replace with a charge rate
		    forcebox.force = currentForceOutput;
	    }
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public void UseWeapon()
    {
	    if (performingAction) return; // DON'T COMBINE THIS WITH THE RETURN STATMENT BELOW! I put it here for a reason. (It will erase the reference to the current weapon if the player spams the action, and the old one will never be destroyed)
	    if (inventoryManager) weaponID = inventoryManager.GetEquippedWeapon();
	    if (weaponID == "") return;
	    performingAction = true;
	    
	    // Create weapon
	    switch (itemPickups.GetItemClass(weaponID))
	    {
		    case "Bladed":
			    weapon = Instantiate(bladedPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
			    StartCoroutine(ActionDuration(TEMPweaponLifetime));
			    if (entityAnimator) entityAnimator.linkFacingToMovement = false;
				//Destroy(weapon, TEMPweaponLifetime);
			    break;
		    case "Bludgeoning":
			    weapon = Instantiate(bludgeoningPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
			    if (entityAnimator) entityAnimator.linkFacingToMovement = false;
			    break;
		    case "Pole-Arm":
			    weapon = Instantiate(polearmPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
			    if (entityAnimator) entityAnimator.linkFacingToMovement = false;
			    break;
		    default:
			    return;
	    }

	    if (weapon.transform.childCount >= 4) if (weapon.transform.GetChild(3).GetComponent<Effect_Sprite_FadeOut>()) 
		    chargeEffect = weapon.transform.GetChild(3).GetComponent<Effect_Sprite_FadeOut>().gameObject;
	    if (weapon.transform.childCount >= 3) forcebox = weapon.transform.GetChild(2).GetComponent<Trigger_Force>();
	    if (weapon.transform.childCount >= 2) hurtbox = weapon.transform.GetChild(1).GetComponent<Trigger_Hurtbox>();
	    if (weapon.transform.childCount >= 1) graphic = weapon.transform.GetChild(0).GetComponent<SpriteRenderer>();
	    angularController2D = weapon.GetComponent<Angular_Controller_2D>();
	    
	    // Assign weapon data
	    if (graphic) graphic.sprite = itemPickups.GetItemIcon(weaponID);
	    if (hurtbox)
	    {
		    hurtbox.effectsEntitiesOnTag = effectsEntitiesOnTag;	
		    hurtbox.damageAmount = itemPickups.GetWeaponDamage(weaponID); // replace with getting system item damage value
		    currentDamageOutput = itemPickups.GetWeaponDamage(weaponID);
	    }
	    if (forcebox)
	    {
		    forcebox.effectsEntitiesOnTag = effectsEntitiesOnTag;
		    forcebox.force = itemPickups.GetWeaponKnockbackForce(weaponID); // replace with getting system item damage value
		    forcebox.effectDuration = itemPickups.GetWeaponEffectDuration(weaponID); // replace with getting system item damage value
		    currentForceOutput = itemPickups.GetWeaponKnockbackForce(weaponID); // replace with getting system item damage value
	    }
	    
	    // Fix rendering issue caused by z depth
	    var weaponScale = weapon.transform.localScale;
	    weapon.transform.localScale = invertZDepth switch
	    {
		    true => new Vector3(weaponScale.x, weaponScale.y, -1),
		    false => new Vector3(weaponScale.x, weaponScale.y, 1),
	    };

	    // Assign alternating slash direction
	    alternatingAttackDirection = !alternatingAttackDirection;
	    if (angularController2D) angularController2D.invertDirection = alternatingAttackDirection;
    }

    public void ReleaseWeapon()
    {	    
	    if (!performingAction) return;
	    print("released");
	    if (itemPickups.GetItemClass(weaponID) != "Bludgeoning" &&
	        itemPickups.GetItemClass(weaponID) != "Pole-Arm") return; 
	    // Hey! Something causes this to occasionally fire after the weapon shouldn't exist. (I just put null checkers to keep it from erroring out)
	    if (hurtbox)
	    {
		    hurtbox.damageAmount = currentDamageOutput;
		    hurtbox.enabled = true;
	    }
	    if (forcebox) forcebox.enabled = true;
	    if (angularController2D) angularController2D.enabled = true;
	    if (chargeEffect) Destroy(chargeEffect);
	    StartCoroutine(ActionDuration(TEMPweaponLifetime));
    }

    public void UseMagic()
    {
	    
    }

    public void UseUtility()
    {
	    
    }
}

