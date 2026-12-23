// This class is meant to hold and utilize local client information only
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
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
    private TileDictionary groundDictionary;
    private TileDictionary cliffDictionary;
    private TileDictionary resourceDictionary;
    private TileDictionary structureDictionary;
    private TileDictionary unitDictionary;
    private TileDictionary otherDictionary;

    public MapInfo mapInfo = new();

    // TODO: Split these up to make them work in parallel
    // TODO: Find an appropriate place to put Addressables.Release(handles);
    public async Task LoadDictionaries()
    {
        var groundDictionaryHandle = Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/GroundDictionary.asset");
        groundDictionary = await groundDictionaryHandle.Task;
        groundDictionary.InitializeDictionary();
        //Addressables.Release(groundDictionaryHandle);

        var cliffDictionaryHandle = Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/CliffDictionary.asset");
        cliffDictionary = await cliffDictionaryHandle.Task;
        cliffDictionary.InitializeDictionary();
        //Addressables.Release(cliffDictionaryHandle);

        var resourceDictionaryHandle = Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/ResourceDictionary.asset");
        resourceDictionary = await resourceDictionaryHandle.Task;
        resourceDictionary.InitializeDictionary();
        //Addressables.Release(resourceDictionaryHandle);

        var structureDictionaryHandle = Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/StructureDictionary.asset");
        structureDictionary = await structureDictionaryHandle.Task;
        structureDictionary.InitializeDictionary();
        //Addressables.Release(structureDictionaryHandle);

        var unitDictionaryHandle = Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/UnitDictionary.asset");
        unitDictionary = await unitDictionaryHandle.Task;
        unitDictionary.InitializeDictionary();
        //Addressables.Release(unitDictionaryHandle);

        var otherDictionaryHandle = Addressables.LoadAssetAsync<TileDictionary>($"Assets/ScriptableObjects/TileDictionaries/OtherDictionary.asset");
        otherDictionary = await otherDictionaryHandle.Task;
        otherDictionary.InitializeDictionary();
        //Addressables.Release(otherDictionaryHandle);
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
}
