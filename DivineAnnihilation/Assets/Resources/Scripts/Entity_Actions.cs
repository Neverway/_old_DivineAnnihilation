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
    private GameObject weapon;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private System_ItemPickups itemPickups;
    [SerializeField] private UI_Inventory_Manager inventoryManager;
    [SerializeField] private GameObject bladedPrefab;
    [SerializeField] private GameObject bludgeoningPrefab;
    [SerializeField] private GameObject polearmPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private IEnumerator ActionTime(float _ActionDuration)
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
	    if (weaponID == "") return;
	    if (performingAction) return;
	    performingAction = true;
	    StartCoroutine(ActionTime(TEMPweaponLifetime));
	    
	    // Create weapon
	    if (itemPickups.GetItemClass(weaponID) == "Bladed") 
		    weapon = Instantiate(bladedPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
	    else if (itemPickups.GetItemClass(weaponID) == "Bludgeoning") 
		    weapon = Instantiate(bludgeoningPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
	    else if (itemPickups.GetItemClass(weaponID) == "Pole-Arm") 
		    weapon = Instantiate(polearmPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
	    else return;
	    var weaponForce = weapon.transform.GetChild(2).GetComponent<Trigger_Force>();
	    var weaponHurtBox = weapon.transform.GetChild(1).GetComponent<Trigger_Hurtbox>();
	    var weaponGraphic = weapon.transform.GetChild(0).GetComponent<SpriteRenderer>();
	    var weaponAngularController = weapon.GetComponent<Angular_Controller_2D>();
	    
	    // Assign weapon data
	    if (weaponGraphic) weaponGraphic.sprite = itemPickups.GetItemIcon(weaponID);
	    if (weaponHurtBox) weaponHurtBox.effectsEntitiesOnTag = effectsEntitiesOnTag;
	    if (weaponHurtBox) weaponHurtBox.damageAmount = itemPickups.GetWeaponDamage(weaponID); // replace with getting system item damage value
	    if (weaponForce) weaponForce.effectsEntitiesOnTag = effectsEntitiesOnTag;
	    if (weaponForce) weaponForce.force = itemPickups.GetWeaponKnockbackForce(weaponID); // replace with getting system item damage value
	    if (weaponForce) weaponForce.effectDuration = itemPickups.GetWeaponEffectDuration(weaponID); // replace with getting system item damage value
	    
	    // Assign alternating slash direction
	    alternatingAttackDirection = !alternatingAttackDirection;
	    weaponAngularController.invertDirection = alternatingAttackDirection;
	    
	    // Destroy weapon
	    Destroy(weapon, TEMPweaponLifetime);
    }

    public void UseMagic()
    {
	    
    }

    public void UseUtility()
    {
	    
    }
}

