using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_Action : MonoBehaviour
{
    [Range(0,3)]
    public int direction;

    public Quaternion[] directionAngles;

    public GameObject swordActionHandle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void SpellAction()
    {
        // Get weapon type
        // Do appropriate action
    }

    private void UtilityAction()
    {
        // Get weapon type
        // Do appropriate action
    }
    
    private void SwingSword()
    {
        
        swordActionHandle.transform.localRotation = directionAngles[direction];
        var entityAnimator = GetComponent<Entity_Animator>();
        if (entityAnimator.faceDirection.y > 0.1) direction = 0;
        if (entityAnimator.faceDirection.y < -0.1) direction = 1;
        if (entityAnimator.faceDirection.x > 0.1) direction = 3;
        if (entityAnimator.faceDirection.x < -0.1) direction = 2;
    }
}
