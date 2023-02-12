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
    [SerializeField] private GameObject bladedPrefab;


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
	    if (performingAction) return;
	    performingAction = true;
	    StartCoroutine(ActionTime(TEMPweaponLifetime));
	    // Create weapon
	    var weapon = Instantiate(bladedPrefab, transform.position+weaponOffset, GetDirection(), gameObject.transform);
	    var weaponForce = weapon.transform.GetChild(2).GetComponent<Trigger_Force>();
	    var weaponHurtBox = weapon.transform.GetChild(1).GetComponent<Trigger_Hurtbox>();
	    var weaponGraphic = weapon.transform.GetChild(0).GetComponent<SpriteRenderer>();
	    var weaponAngularController = weapon.GetComponent<Angular_Controller_2D>();
	    // Assign damage
	    if (weaponHurtBox) weaponHurtBox.damageAmount = 40; // replace with getting system item damage value
	    // Assign targets
	    if (weaponForce) weaponForce.effectsEntitiesOnTag = effectsEntitiesOnTag;
	    if (weaponHurtBox) weaponHurtBox.effectsEntitiesOnTag = effectsEntitiesOnTag;
	    // Assign graphic
	    if (weaponGraphic) weaponGraphic.sprite = itemPickups.GetItemIcon(weaponID);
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

