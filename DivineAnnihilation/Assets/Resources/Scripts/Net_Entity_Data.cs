//========== Neverway 2022 Project Script | Written by Unknown Dev ============
// 
// Purpose: Assign things like the player name and character
// Applied to: The root of a netPlayer
//
//=============================================================================

using TMPro;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class Net_Entity_Data : NetworkBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool characterInitialized;
    private float randomInt;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Net_ClientData clientData;
    private Animator entityAnimator;
    [SerializeField] private RuntimeAnimatorController[] randomCharacters;
    [SerializeField] private TMP_Text nameTag;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    clientData = FindObjectOfType<Net_ClientData>();
	    entityAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
	    randomInt = Random.Range(0, 2);
	    print(randomInt);
	    UpdateNameServerRPC(NetworkManager.Singleton.LocalClientId, clientData.netUsername);
	    if (characterInitialized) return;
		entityAnimator.runtimeAnimatorController = randomCharacters[Mathf.RoundToInt(randomInt)];
		characterInitialized = true;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    [ServerRpc (RequireOwnership = false)]
    private void UpdateNameServerRPC(ulong _localID, string _username)
    {
	    if (_username.Length > 16) return;
	    UpdateNameClientRPC(_localID, _username);
    }
    
    [ClientRpc]
    private void UpdateNameClientRPC(ulong _localID, string _username)
    {
	    if (_localID == GetComponent<NetworkObject>().OwnerClientId)
	    {
		    Debug.Log("I am the targeted Entity!");
		    nameTag.text = _username;
	    }
    }
}

