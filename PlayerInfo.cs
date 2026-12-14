// This class is meant to hold and utilize local client information only
using UnityEngine;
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

    public MapInfo mapInfo;

    public void UpdateMapVisualLayout()
    {
        for (int x = 0; x < mapInfo.width; x++)
        {
            for (int y = 0; y < mapInfo.height; y++)
            {
                //terrainMap.SetTile(new Vector3Int(x, y, 0), );
            }
        }
    }

    public void RemoveLoadOverlay() { loadOverlay.SetActive(false); }
}
