//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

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
    private bool performingAction;
    private bool alternatingAttackDirection;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private System_ItemPickups itemPickups;
    private GameObject weapon;
    private Trigger_Hurtbox hurtbox;
    private SpriteRenderer graphic;
    private Angular_Controller_2D angularController2D;
    private Trigger_Force forcebox;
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
	    performingAction = false;
    }

    private void Start()
    {
	    itemPickups = FindObjectOfType<System_ItemPickups>();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private Quaternion GetDirection()
    {
	    // Added direction checker
	    var entityAnimator = GetComponent<Entity_Animator>();
	    if (entityAnimator.GetFaceDirection().y > 0.1) return new Quaternion(0, 0, 0, 0);
	    if (entityAnimator.GetFaceDirection().y < -0.1) return new Quaternion(0, 0, 180, 0);
	    if (entityAnimator.GetFaceDirection().x > 0.1) return new Quaternion(90, 90, 0, 0);
	    if (entityAnimator.GetFaceDirection().x < -0.1) return new Quaternion(90, -90, 0, 0);
	    return new Quaternion(0, 0, 0, 0);
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void UseWeapon()
    {
	    if (inventoryManager) weaponID = inventoryManager.GetEquippedWeapon();
	    if (weaponID == "" || performingAction) return;
	    performingAction = true;
	    StartCoroutine(ActionDuration(TEMPweaponLifetime));
	    
	    // Create weapon
	    switch (itemPickups.GetItemClass(weaponID))
	    {
		    case "Bladed":
			    weapon = Instantiate(bladedPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
			    break;
		    case "Bludgeoning":
			    weapon = Instantiate(bludgeoningPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
			    break;
		    case "Pole-Arm":
			    weapon = Instantiate(polearmPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
			    break;
		    default:
			    return;
	    }
	    forcebox = weapon.transform.GetChild(2).GetComponent<Trigger_Force>();
	    hurtbox = weapon.transform.GetChild(1).GetComponent<Trigger_Hurtbox>();
	    graphic = weapon.transform.GetChild(0).GetComponent<SpriteRenderer>();
	    angularController2D = weapon.GetComponent<Angular_Controller_2D>();
	    
	    // Assign weapon data
	    if (graphic) graphic.sprite = itemPickups.GetItemIcon(weaponID);
	    if (hurtbox)
	    {
		    hurtbox.effectsEntitiesOnTag = effectsEntitiesOnTag;	
		    hurtbox.damageAmount = itemPickups.GetWeaponDamage(weaponID); // replace with getting system item damage value
	    }
	    if (forcebox)
	    {
		    forcebox.effectsEntitiesOnTag = effectsEntitiesOnTag;
		    forcebox.force = itemPickups.GetWeaponKnockbackForce(weaponID); // replace with getting system item damage value
		    forcebox.effectDuration = itemPickups.GetWeaponEffectDuration(weaponID); // replace with getting system item damage value
	    }
	    
	    // Assign alternating slash direction
	    alternatingAttackDirection = !alternatingAttackDirection;
	    angularController2D.invertDirection = alternatingAttackDirection;
	    
	    // Destroy weapon
	    Destroy(weapon, TEMPweaponLifetime);
    }

    public void ReleaseWeapon()
    {
	    print("released");
	    if (itemPickups.GetItemClass(weaponID) != "Bludgeoning" &&
	        itemPickups.GetItemClass(weaponID) != "Pole-Arm") return;
    }

    public void UseMagic()
    {
	    
    }

    public void UseUtility()
    {
	    
    }
}

