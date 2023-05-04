//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========
// 
// Purpose: Manages an entity's health, movement, and speed in a game
// Applied to: The root of an entity
//
//=============================================================================

using System.Collections;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Entity : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("The possessing controller of this entity")]
    public Entity_Brain brain;
    [Tooltip("The stats of this entity")]
    public Entity_Stats stats;

    
    //=-----------------=
    // Private Variables
    //=-----------------=
    [Header("Read-Only")]
    public float currentSpeed;
    public Vector2 moveDirection;
    public Vector2 faceDirection;
    public bool paused;
    public float currentHealth;
    public Entity target;
    private Vector2 storedMoveDirection; // used to restore momentum when un-pausing the entity
    private float storedAnimationSpeed; // used to restore animation when un-pausing the entity
    private bool invulnerable;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Rigidbody2D entityRigidbody;
    private Animator animator;
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int LastX = Animator.StringToHash("LastX");
    private static readonly int LastY = Animator.StringToHash("LastY");
    public NetworkObject netObject;
    private Net_Entity_Data netEntity;
    public GameObject interactPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
        brain.EntityAwake(this);
        
        // Get references
        entityRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        netObject = GetComponent<NetworkObject>();
        netEntity = GetComponent<Net_Entity_Data>();
        
        // Set initial values (I'm not sure this should stay here)
        currentSpeed = stats.walkSpeed;
        currentHealth = stats.maxHealth;
    }

    private void Update()
    {
        if (stats.animationController) animator.runtimeAnimatorController = stats.animationController;
        if (!brain) { Debug.LogWarning("The brain.Think function is trying to be called, but there's no brain component applied to this entity!", this); return; }
        if (!paused) brain.Think(this);
    }

    private void FixedUpdate()
    {
        UpdateMovement();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void UpdateMovement()
    {
        // Update object position
        var position = transform.position;
        entityRigidbody.MovePosition(position + new Vector3(moveDirection.x, moveDirection.y, position.z) * (currentSpeed * Time.fixedDeltaTime));
        
        // Set current movement to animator
        if (animator)
        {
            if (netObject && !netObject.IsOwner) return;
            animator.SetFloat(MoveX, moveDirection.x);
            animator.SetFloat(MoveY, moveDirection.y);
            if (moveDirection.x != 0 || moveDirection.y != 0) { faceDirection = moveDirection; }
            animator.SetFloat(LastX, faceDirection.x);
            animator.SetFloat(LastY, faceDirection.y);
        }
    }
    
    private IEnumerator DamageCooldown()
    {
        yield return new WaitForSeconds(stats.invulnerabilityDuration);
        invulnerable = false;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void SetMovement(Vector2 _movement)
    {
        moveDirection = _movement;
    }
    
    public void SetSprinting(bool _isSprinting)
    {
        // Error: No stats on entity
        if (!stats) { Debug.LogWarning("The AddHealth function is trying to be called, but there's no stats component applied to this entity!"); return; }
        
        // Set movement speed
        currentSpeed = _isSprinting ? stats.runSpeed : stats.walkSpeed;
    }

    public void AddHealth(float _value)
    {
        // Error: No stats on entity
        if (!stats) { Debug.LogWarning("The AddHealth function is trying to be called, but there's no stats component applied to this entity!"); return; }

        if (invulnerable) return;
        switch (_value)
        {
            case < 0 when animator:
                animator.Play("Hurt");
                invulnerable = true;
                break;
            case > 0 when animator:
                animator.Play("Heal");
                invulnerable = true;
                break;
        }

        // Modify the health value, then clamp the result to the health range
        currentHealth += _value;
        currentHealth = Mathf.Clamp(currentHealth, 0f, stats.maxHealth);
        StartCoroutine("DamageCooldown");
    }

    public void Pause()
    {
        if (animator)
        {
            storedAnimationSpeed = animator.speed;
            animator.enabled = false;
        }
        storedMoveDirection = moveDirection;
        SetMovement(new Vector2(0, 0));
        paused = true;
    }

    public void Unpause()
    {
        if (animator) animator.enabled = true;
        SetMovement(storedMoveDirection);
        paused = false;
    }

    public void Interact()
    {
        // Get Interaction direction
        int directionalRotation = 0;
        
        if (faceDirection.y == 1)
        {
            directionalRotation = 0; 
            print("Up");
        }

        if (faceDirection.y == -1)
        {
            directionalRotation = 180; 
            print("Down");
        }

        if (faceDirection.x == 1)
        {
            directionalRotation = -90; 
            print("Right");
        }

        if (faceDirection.x == -1)
        {
            directionalRotation = 90; 
            print("Left");
        }
        print(directionalRotation);
        if (netEntity) netEntity.InteractServerRPC(NetworkManager.Singleton.LocalClientId, directionalRotation);
        else Instantiate(interactPrefab, transform.position, Quaternion.Euler(0, 0, directionalRotation));
    }
}

