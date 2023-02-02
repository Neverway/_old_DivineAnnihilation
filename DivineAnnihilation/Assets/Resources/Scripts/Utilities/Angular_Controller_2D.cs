//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Angular_Controller_2D : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float speed;
    public float velocity;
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

        // Update object position
        entityRigidbody.AddTorque(velocity * (speed * Time.fixedDeltaTime));
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}