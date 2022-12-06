//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================

using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Linear_Controller_2D : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float speed;
    public Vector2 velocity;
    [SerializeField] private bool invertHorizontalAxis;
    [SerializeField] private bool invertVerticalAxis;
    [SerializeField] private bool useBuiltInAnimationTags;
    

    //=-----------------=
    // Private Variables
    //=-----------------=
    private int horizontalInversion;
    private int verticalInversion;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Rigidbody2D entityRigidbody;
    


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    entityRigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
	    if (!useBuiltInAnimationTags) return;
    }

    private void FixedUpdate()
    {
	    // Invert horizontal axis
	    if (invertHorizontalAxis) velocity.x *= -1;
	    
	    // Invert vertical axis
	    if (invertVerticalAxis) velocity.y *= -1;

	    // Update object position
	    entityRigidbody.MovePosition(entityRigidbody.position + new Vector2(velocity.x, velocity.y) * (speed * Time.fixedDeltaTime));
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}
