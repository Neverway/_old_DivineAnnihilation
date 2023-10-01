//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Component
// Purpose: Show the health of a specified entity
// Applied to: A UI image element that you want an entity's health to appear on
//
//=============================================================================

using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Text))]
public class UI_Text_EntityGold : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool includeHeader;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private TMP_Text textTarget;
    [SerializeField] private Entity targetEntity;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        textTarget = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        // Update Health Bar
        if (targetEntity)
        {
            if (includeHeader)
            {
                textTarget.text = $"<color=#fff97e>Gold: {targetEntity.currentGold.ToString()}";
            }
            else
            {
                textTarget.text = $"<color=#fff97e>{targetEntity.currentGold.ToString()}";
            }
        }
        else textTarget.text = "0";
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

