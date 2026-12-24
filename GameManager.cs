using UnityEngine;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using System.Linq;
using UnityEngine.AddressableAssets;
using System.Collections.Generic;

// Server management for gameplay
public class GameManager : NetworkBehaviour
{
    // Variables
    private HashSet<ulong> playersReady = new();
    [SerializeField] private PlayerInfo playerInfo;
    [SerializeField] private PlayerInputStateManager playerInputStateManager;
    private MapInfo mapInfo = new();
    private PlayerRoster playerRoster;
    private ISession session;

    // Functions
    private void Start()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.SceneManager.OnSceneEvent += HandleSceneEvent;
        }
    }

    private void HandleSceneEvent(SceneEvent sceneEvent)
    {
        // Only the server handles scene events
        if (!IsServer) return;

        // Wait for all clients to arrive before spawning client specific objects with the camera being last
        if (sceneEvent.SceneEventType == SceneEventType.LoadEventCompleted)
        {
            // Spawn player objects, units, structures, then camera
            LoadScene();
        }
    }

    // Server only function to organize and communicate starting information for all clients
    private async void LoadScene()
    {
        // Get the player roster
        playerRoster = FindAnyObjectByType<ServerManager>().GetPlayerRoster();

        // Get session info
        session = MultiplayerService.Instance.Sessions.Values.FirstOrDefault();

        // Get map template
        string mapName = session.Properties["Map"].Value;
        var mapTemplateHandle = Addressables.LoadAssetAsync<MapTemplate>($"Assets/ScriptableObjects/Maps/{mapName}.asset");
        MapTemplate mapTemplate = await mapTemplateHandle.Task;

        // Initialize mapInfo server-side
        mapInfo.InitializeMapInfoForServer(mapTemplate);

        // Release the map template from memory when all done with it
        if (mapTemplateHandle.IsValid())
        {
            Addressables.Release(mapTemplateHandle);
        }

        // Create the map for the clients
        for (int i = 1; i <= playerRoster.GetPlayerCount(); i++)
        {
            NetMapInfo netMapInfo = new();
            netMapInfo.SetInfo(mapInfo.CreateMapInfoForClient(i));
            RpcParams sendParams = RpcTarget.Single(playerRoster.GetPlayersRpcId(i), RpcTargetUse.Temp);
            InitializeClientsMapRpc(netMapInfo, sendParams);
        }

        // TODO: Implement a networked timer
        /*
        if (session.Properties["Timer"].Value == "Yes")
        {
            Debug.Log("Timer on");
        }
        else
        {
            Debug.Log("Timer off");
        }
        */
    }

    // RPCs
    [Rpc(SendTo.SpecifiedInParams)]
    private void InitializeClientsMapRpc(NetMapInfo netMap, RpcParams rpcParams = default)
    {
        netMap.CopyToNewMapInfo(playerInfo.mapInfo);
        InitializeClientsMap();
    }
    // Helper to above function
    private async void InitializeClientsMap()
    {
        await playerInfo.LoadDictionaries();
        playerInfo.UpdateMapVisualLayout();
        SetPlayerReadyRpc(NetworkManager.Singleton.LocalClientId);
    }

    // Start game when all clients report they are ready
    [Rpc(SendTo.Server)]
    private void SetPlayerReadyRpc(ulong id)
    {
        playersReady.Add(id);

        bool ready = true;
        for (int i = 1; i <= playerRoster.GetPlayerCount(); i++)
        {
            if (!playersReady.Contains(playerRoster.GetPlayersRpcId(i)))
            {
                ready = false;
                break;
            }
        }

        if (ready)
        {
            StartGameRpc();
        }
    }

    // Remove the loading screen at the start of the screen that is hiding the visuals until all is loaded in appropriately
    [Rpc(SendTo.ClientsAndHost)]
    private void StartGameRpc()
    {
        playerInfo.RemoveLoadOverlay();
        playerInputStateManager.EnterPlayerTurnState();
    }
}
