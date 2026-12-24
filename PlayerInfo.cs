// This class is meant to hold and utilize local client information only
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Tilemaps;

public class PlayerInfo : MonoBehaviour
{
    // Variables
    [SerializeField] private GameObject loadOverlay;
    [SerializeField] private Tilemap terrainMap;
    [SerializeField] private Tilemap cliffMap;
    [SerializeField] private Tilemap resourceMap;
    [SerializeField] private Tilemap structureMap;
    [SerializeField] private Tilemap unitMap;
    [SerializeField] private Tilemap otherMap;
    private TileDictionary groundDictionary;
    private TileDictionary cliffDictionary;
    private TileDictionary resourceDictionary;
    private TileDictionary structureDictionary;
    private TileDictionary unitDictionary;
    private TileDictionary otherDictionary;
    private List<AsyncOperationHandle<TileDictionary>> tDictionaryHandles = new();  // This is parallel to the tile dictionaries above
    private Vector3Int gameCursorLocation = new();
    public MapInfo mapInfo = new();

    // TODO: Find an appropriate place to put Addressables.Release(handles);
    public async Task LoadDictionaries()
    {
        // Fill the tile dictionary handles in the order that the dictionaries are written above (it also matches tile map layer order)
        tDictionaryHandles.Add(Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/GroundDictionary.asset"));
        tDictionaryHandles.Add(Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/CliffDictionary.asset"));
        tDictionaryHandles.Add(Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/ResourceDictionary.asset"));
        tDictionaryHandles.Add(Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/StructureDictionary.asset"));
        tDictionaryHandles.Add(Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/UnitDictionary.asset"));
        tDictionaryHandles.Add(Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/OtherDictionary.asset"));

        // Load the dictionaries
        List<Task> tasks = new();
        for (int i = 0; i < tDictionaryHandles.Count; i++)
        {
            tasks.Add(tDictionaryHandles[i].Task);
        }

        await Task.WhenAll(tasks);

        // Assign the dictionaries
        groundDictionary = tDictionaryHandles[0].Result;
        groundDictionary.InitializeDictionary();
        cliffDictionary = tDictionaryHandles[1].Result;
        cliffDictionary.InitializeDictionary();
        resourceDictionary = tDictionaryHandles[2].Result;
        resourceDictionary.InitializeDictionary();
        structureDictionary = tDictionaryHandles[3].Result;
        structureDictionary.InitializeDictionary();
        unitDictionary = tDictionaryHandles[4].Result;
        unitDictionary.InitializeDictionary();
        otherDictionary = tDictionaryHandles[5].Result;
        otherDictionary.InitializeDictionary();
    }

    // TODO: Will need to be updated later for fog of war
    public void UpdateMapVisualLayout()
    {
        for (int x = 0; x < mapInfo.width; x++)
        {
            for (int y = 0; y < mapInfo.height; y++)
            {
                TileInfo tile = mapInfo.GetTile(x, y);
                string key = GetGroundKey(tile);
                if (key != null) terrainMap.SetTile(new Vector3Int(x, y, 0), groundDictionary[key]);
                key = GetCliffKey(tile);
                if (key != null) cliffMap.SetTile(new Vector3Int(x, y, 0), cliffDictionary[key]);
                key = GetResourceKey(tile);
                if (key != null) resourceMap.SetTile(new Vector3Int(x, y, 0), resourceDictionary[key]);
                //structureMap
                //unitMap
            }
        }
    }

    private string GetGroundKey(TileInfo tile)
    {
        return (tile.elevation != 0) ? $"Ground{tile.elevation}" : null;
    }

    private string GetCliffKey(TileInfo tile)
    {
        string key = "Cliff";

        key += tile.cliffNorth ? "N" : "";
        key += tile.cliffEast ? "E" : "";
        key += tile.cliffSouth ? "S" : "";
        key += tile.cliffWest ? "W" : "";

        if (key == "Cliff")
        {
            return null;
        }

        return key;
    }

    private string GetResourceKey(TileInfo tile)
    {
        return (tile.resourceType != TileInfo.ResourceType.None) ? $"{tile.resourceType}Resource" : null;
    }

    public void RemoveLoadOverlay() { loadOverlay.SetActive(false); }

    public void DisplayGameCursor(Vector2 mousePos)
    {
        Vector3Int mouseLocation = otherMap.WorldToCell(mousePos);

        // Check if mouse location is within map bounds
        int x = mouseLocation.x;
        int y = mouseLocation.y;
        bool inBounds = (x >= 0 && x < mapInfo.width && y >= 0 && y < mapInfo.height);

        // If the mouse is in a new cell, change the cursor location to it
        if (gameCursorLocation != mouseLocation && inBounds)
        {
            otherMap.SetTile(gameCursorLocation, null);
            otherMap.SetTile(mouseLocation, otherDictionary["GameCursor"]);
            gameCursorLocation = mouseLocation;
        }
    }
}
