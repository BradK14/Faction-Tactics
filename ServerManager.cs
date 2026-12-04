// TODO: Seriously take a look at this file because it is older and filled with bad code that is thoroughly connected to a player's menu
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class ServerManager : NetworkBehaviour
{
    // FixedString32Bytes has a max of 30 characters
    private NetworkVariable<Dictionary<FixedString32Bytes, bool>> playersReady = new NetworkVariable<Dictionary<FixedString32Bytes, bool>>();  // TODO: Making this variable public changes its behaviour for some reason
    private MenuHandler menuHandler;
    //private string playerName; // TEMPORARY SIMPLE SOLUTION TO NAMING A PLAYER
    private PlayerRoster playerRoster = new();
    private int playerCount = 0;

    public PlayerRoster GetPlayerRoster() { return playerRoster; }

    public override void OnNetworkSpawn()
    {
        // Create a unique ID if none is found
        /*
        if (!PlayerPrefs.HasKey("GUID"))
        {
            PlayerPrefs.SetString("GUID", System.Guid.NewGuid().ToString());
            PlayerPrefs.Save();
        }
        */
        if (IsServer)
        {
            if (IsHost)
            {
                ulong clientId = NetworkManager.Singleton.LocalClientId;
                // TODO: Change first value to fill an empty player slot, and change the second value to an Authentication
                playerRoster.AddPlayer(++playerCount, clientId.ToString(), clientId);
            }

            // TODO: Implement these callbacks for collecting Unity Authenticated playerIds
            //NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
            //NetworkManager.Singleton.ConnectionApprovalCallback += HandleConnectionApproval;
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            //NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

        }

        menuHandler = FindAnyObjectByType<MenuHandler>();
        menuHandler.SetServerManager(this);

        if (playersReady.Value == null && IsServer)
        {
            playersReady.Value = new Dictionary<FixedString32Bytes, bool>();
        }
        //playersReady.OnValueChanged += OnPlayersReadyVariableChanged;  TODO: Decide to get rid of this or implement it
        //playerName = $"Player {NetworkManager.Singleton.LocalClientId + 1}";
        AddPlayerReadyValueRpc(NetworkManager.Singleton.LocalClientId);

        SyncPlayerTextRpc();
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            // TODO: Implement these after the callbacks have been implemented
            //NetworkManager.Singleton.ConnectionApprovalCallback -= HandleConnectionApproval;
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            //NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    // TODO: Implement this to handle connections using Unity Authentication
    /*
    private void HandleConnectionApproval(
        NetworkManager.ConnectionApprovalRequest request,
        NetworkManager.ConnectionApprovalResponse response)
    {
        // TODO: Receive playerId here and immediately set everything needed into the playerRoster.  Remove playerRoster code from OnClientConnected.

        response.Approved = true;
        response.CreatePlayerObject = true;
    }
    */

    // Temporary solution to connecting clients
    private void OnClientConnected(ulong clientId)
    {
        playerRoster.AddPlayer(++playerCount, clientId.ToString(), clientId);
    }

    private void OnClientDisconnected(ulong clientId)
    {
        // TODO: Remove from playerRoster
    }

    // TODO: Decide if this is how I would like to change the player ready values or not
    /*
    private void OnPlayersReadyVariableChanged(Dictionary<FixedString32Bytes, bool> prev, Dictionary<FixedString32Bytes, bool> newValue)
    {
        Debug.Log($"Player Count from variable change function: {prev.Count} -> {newValue.Count}");
    }
    */

    public void SetReady(bool r)
    {
        SetReadyRpc(r, NetworkManager.Singleton.LocalClientId);
    }

    [Rpc(SendTo.Server)]
    private void AddPlayerReadyValueRpc(ulong id)
    {
        AddPlayerReadyValueImmediatelyRpc(id);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AddPlayerReadyValueImmediatelyRpc(ulong id)
    {
        playersReady.Value[$"Player {id + 1}"] = false;
    }

    [Rpc(SendTo.Server)]
    private void SetReadyRpc(bool r, ulong id)
    {
        SetReadyInUIRpc(r, id);

        playersReady.Value[$"Player {id + 1}"] = r;

        // Check if lobby is full and all players are ready then start the game (load the next scene)
        if (playersReady.Value.Count == 2)
        {
            bool ready = true;
            for (int i = 0; i < playersReady.Value.Count; i++)
            {
                if (!playersReady.Value[$"Player {i + 1}"])
                {
                    ready = false;
                    break;
                }
            }

            if (ready)
            {
                var sceneLoadStatus = NetworkManager.Singleton.SceneManager.LoadScene("GameScene", UnityEngine.SceneManagement.LoadSceneMode.Single);

                if (sceneLoadStatus != SceneEventProgressStatus.Started)
                {
                    Debug.LogWarning($"Failed to load scene: {sceneLoadStatus}");
                }
            }
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SetReadyInUIRpc(bool r, ulong id)
    {
        if (NetworkManager.Singleton.LocalClientId == id)
        {
            menuHandler.SetSessionPrepButtonValues(r);
        }

        menuHandler.SetPlayerTextReadyState(r, $"Player {id + 1}");
    }

    [Rpc(SendTo.Server)]
    private void SyncPlayerTextRpc()
    {
        UpdatePlayerTextRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void UpdatePlayerTextRpc()
    {
        menuHandler.SyncPlayerText(playersReady.Value);
    }

    public void RemovePlayer()
    {
        RemovePlayerRpc(NetworkManager.Singleton.LocalClientId);
    }

    [Rpc(SendTo.Server)]
    private void RemovePlayerRpc(ulong id)
    {
        playersReady.Value.Remove($"Player {id + 1}");
        playerCount--;
        // TODO: Remove the player from the playerRoster
        UpdatePlayerTextRpc();
    }
}
