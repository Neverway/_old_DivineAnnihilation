using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_Action : MonoBehaviour
{
    public bool doAction;

    public GameObject swordActionHandle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!doAction) return;
        var entityAnimator = GetComponent<Entity_Animator>();
        if (entityAnimator.faceDirection.x != 0)
        {
            print("Hiya");
            if (entityAnimator.faceDirection.x > 0.1) swordActionHandle.transform.localRotation = new Quaternion(0,0,90,0);
            if (entityAnimator.faceDirection.x < -0.1) swordActionHandle.transform.localRotation = new Quaternion(0,0,-90,0);
        }
        else if (entityAnimator.faceDirection.y != 0)
        {
            print("Wahoo");
            if (entityAnimator.faceDirection.y > 0.1) swordActionHandle.transform.localRotation = new Quaternion(0,0,0,0);
            if (entityAnimator.faceDirection.y < -0.1) swordActionHandle.transform.localRotation = new Quaternion(0,0,180,0);
        }
    }
}
