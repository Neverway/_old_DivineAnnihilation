//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu_NetServer : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    [SerializeField] private Button startHostButton;
    [SerializeField] private Button startClientButton;
    [SerializeField] private TMP_InputField targetAddressField;
    [SerializeField] private TMP_InputField targetPortField;
    private System_SceneLoader sceneLoader;
    private UnityTransport transport;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    startHostButton.onClick.AddListener(() =>
	    {
		    Debug.Log("Network: Host");
		    NetworkManager.Singleton.StartHost();
		    gameObject.GetComponent<UI_Menu>().CloseMenu();
		    NetworkManager.Singleton.SceneManager.LoadScene("mp_lobby", LoadSceneMode.Single);
	    });
	    startClientButton.onClick.AddListener(() =>
	    {
		    Debug.Log("Network: Client");
		    NetworkManager.Singleton.StartClient();
		    gameObject.GetComponent<UI_Menu>().CloseMenu();
		    NetworkManager.Singleton.SceneManager.LoadScene("mp_lobby", LoadSceneMode.Single);
	    });

	    transport = FindObjectOfType<UnityTransport>();
    }

    private void Update()
    {
	    if (targetAddressField.text == "") transport.ConnectionData.Address = "127.0.0.1";
	    if (targetPortField.text == "") transport.ConnectionData.Port =  ushort.Parse("25566");
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void UpdatedAddressField()
    {
	    if (!transport) return;
	    transport.ConnectionData.Address = targetAddressField.text;
    }
    public void UpdatedPortField()
    {
	    if (!transport) return;
	    transport.ConnectionData.Port = ushort.Parse(targetPortField.text);
    }
}

