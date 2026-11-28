using UnityEngine;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using System.Linq;
using UnityEngine.Tilemaps;

public class GameManager : NetworkBehaviour
{
    // Variables
    [SerializeField] private GameObject loadOverlay;
    [SerializeField] private Tilemap terrainMap;
    [SerializeField] private Tile exampleTile;  // FOR TEST PURPOSES ONLY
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
        // Get session info
        session = MultiplayerService.Instance.Sessions.Values.FirstOrDefault();
        if (session != null)
        {
            Debug.Log($"Session Name: {session.Name}");
            Debug.Log($"Session ID: {session.Id}");
            Debug.Log($"Join Code: {session.Code}");
            Debug.Log($"Players: {session.PlayerCount} / {session.MaxPlayers}");

            if (session.Properties.TryGetValue("Map", out SessionProperty m))
            {
                Debug.Log($"Map: {m.Value}");
            }

            if (session.Properties.TryGetValue("Timer", out SessionProperty t))
            {
                Debug.Log($"Timer: {t.Value}");
            }
        }

        // Map
        CreateMapRPC(5, 5);

        // Delay to test
        //await Awaitable.WaitForSecondsAsync(5.0f);

        // Drop the load overlay
        RemoveLoadOverlayRpc();
    }

    // RPCs
    // TODO: Make this method create a map with details led by logic fed by the server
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

    [Rpc(SendTo.ClientsAndHost)]
    private void RemoveLoadOverlayRpc()
    {
        loadOverlay.SetActive(false);
    }
}
