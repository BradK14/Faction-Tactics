using UnityEngine;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using System.Linq;
using UnityEngine.Tilemaps;
using UnityEngine.AddressableAssets;

public class GameManager : NetworkBehaviour
{
    // Variables
    [SerializeField] private GameObject loadOverlay;
    [SerializeField] private Tilemap terrainMap;
    [SerializeField] private Tile exampleTile;  // FOR TEST PURPOSES ONLY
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
            Debug.Log("All clients here");

            LoadScene();
        }
    }

    // TODO: This function is filled with work in progress/proof of concept stuff that needs more work
    // Server only function to organize and communicate starting information for all clients
    private async void LoadScene()
    {
        // Get the player roster
        playerRoster = FindAnyObjectByType<ServerManager>().GetPlayerRoster();

        // Get session info
        session = MultiplayerService.Instance.Sessions.Values.FirstOrDefault();

        // Get map template
        string mapName = session.Properties["Map"].Value;
        var mapTemplateHandle = Addressables.LoadAssetAsync<MapTemplate>($"Assets/ScriptableObjects/{mapName}.asset");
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
            RpcParams sendParams = RpcTarget.Single(playerRoster.GetPlayersRpcId(i), RpcTargetUse.Temp);
            //CreateClientsMapRpc(mapInfo.CreateMapInfoForClient(i), sendParams);
        }

        // TODO: Implement a networked timer
        if (session.Properties["Timer"].Value == "Yes")
        {
            Debug.Log("Timer on");
        }
        else
        {
            Debug.Log("Timer off");
        }

        // Drop the load overlay
        RemoveLoadOverlayRpc();
    }

    // RPCs
    // TODO: Make this method create a map with details led by logic fed by the server
    /*
    [Rpc(SendTo.ClientsAndHost)]
    private void CreateMapRPC(int width, int height)  // TODO: Add a list of tile locations that are visible to the player with tile information
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                terrainMap.SetTile(new Vector3Int(x, y, 0), exampleTile);  // TODO: Replace exampleTile with basic 
            }
        }
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void CreateClientsMapRpc(MapInfo map, RpcParams rpcParams = default)
    {
        for (int x = 0; x < map.width; x++)
        {
            for (int y = 0; y < map.height; y++)
            {
                terrainMap.SetTile(new Vector3Int(x, y, 0), exampleTile);  // TODO: Replace exampleTile with basic 
            }
        }
    }
    */

    [Rpc(SendTo.ClientsAndHost)]
    private void RemoveLoadOverlayRpc()
    {
        loadOverlay.SetActive(false);
    }
}
