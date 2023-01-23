//======== Neverway 2022 Project Script | Written by Arthur Aka Liz ===========

using UnityEngine;

[RequireComponent(typeof(Entity_Movement))]
[RequireComponent(typeof(Animator))]
public class Entity_Animator : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Vector2 faceDirection;
    [SerializeField] private bool linkFacingToMovement = true;
    [SerializeField] private Transform faceTarget;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private Vector2 startingFaceDirection;
    private Transform startingFaceTarget;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Movement entityMovement;
    private Animator animator;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    entityMovement = GetComponent<Entity_Movement>();
	    animator = GetComponent<Animator>();
	    startingFaceDirection = faceDirection;
	    startingFaceTarget = faceTarget;
    }

    private void Update()
    {
	    // Async Animation
	    if (!linkFacingToMovement)
	    {
		    // If a faceTarget is set, set faceDirection to faceTarget
		    if (faceTarget)
		    {
			    faceDirection = new Vector2(
				    (transform.position.x-faceTarget.position.x)*-1, 
				    (transform.position.y-faceTarget.position.y)*-1);
		    }
		    // If entity is moving, write face direction to animator move
		    if (entityMovement.moveDirection.x != 0 || entityMovement.moveDirection.y != 0)
		    {
			    animator.SetFloat("MoveX", faceDirection.x);
			    animator.SetFloat("MoveY", faceDirection.y);
		    }
		    // If entity is not moving, write face direction to animator last and write 0 to animator move
		    else
		    {
			    animator.SetFloat("MoveX", 0);
			    animator.SetFloat("MoveY", 0);
			    animator.SetFloat("LastX", faceDirection.x);
			    animator.SetFloat("LastY", faceDirection.y);
		    }
	    }
	    else
	    {
		    animator.SetFloat("MoveX", entityMovement.moveDirection.x);
		    animator.SetFloat("MoveY", entityMovement.moveDirection.y);
		    if (entityMovement.moveDirection.x != 0 || entityMovement.moveDirection.y != 0) { faceDirection = entityMovement.moveDirection; }
		    animator.SetFloat("LastX", faceDirection.x);
		    animator.SetFloat("LastY", faceDirection.y);
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void Play(string _stateName)
    {
	    animator.Play(_stateName);
    }

    public void SetFaceTarget(GameObject _faceTarget)
    {
	    if (_faceTarget != null) faceTarget = _faceTarget.transform;
    }

    public void ResetFaceDirection()
    {
	    faceTarget = startingFaceTarget;
	    faceDirection = startingFaceDirection;
    }

    public string GetFaceDirection()
    {
	    var facingHorizontal = Mathf.Max(Mathf.Abs(faceDirection.x), Mathf.Abs(faceDirection.y)) == Mathf.Abs(faceDirection.x);
	    print(facingHorizontal + " |" + Mathf.Abs(faceDirection.x));
	    if (facingHorizontal)
	    {
		    if (faceDirection.x >= 0.1) return "Left";
		    if (faceDirection.x <= -0.1) return "Right";
	    }
	    else
	    {
		    if (faceDirection.y > 0.1) return "Front";
		    if (faceDirection.y < -0.1) return "Back";
	    }
	    return "";
    }
}

