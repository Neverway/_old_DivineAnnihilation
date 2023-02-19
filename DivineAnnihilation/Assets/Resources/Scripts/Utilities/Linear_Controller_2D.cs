//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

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

    private void FixedUpdate()
    {
        // Invert horizontal axis
        if (invertHorizontalAxis) velocity.x *= -1;
	    
        // Invert vertical axis
        if (invertVerticalAxis) velocity.y *= -1;

        // Update object position
        print(transform.position);
        entityRigidbody.MovePosition(transform.position + new Vector3(velocity.x, velocity.y, transform.position.z) * (speed * Time.fixedDeltaTime));
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}