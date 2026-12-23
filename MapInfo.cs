using UnityEngine;
using System.Collections.Generic;

public class TileInfo
{
    public int x;
    public int y;

    public bool visible = false;
    public bool seen = false;

    public int elevation = 0;
    public bool cliffNorth = false;
    public bool cliffEast = false;
    public bool cliffSouth = false;
    public bool cliffWest = false;
    public enum ResourceType { None, Purple, Red, Blue }
    public ResourceType resourceType;
    public int resourcesLeft = 0;

    // TODO: Implement these
    //public UnitInfo unit = null;
    //public StructureInfo structure = null;
}

public class MapInfo
{
    public int width;
    public int height;

    public List<TileInfo> tiles = new();

    // Access a tile using x, y coordinates
    public TileInfo GetTile(int x, int y)
    {
        // Return null if out of bounds
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return null;
        }

        int index = y * width + x;
        return tiles[index];
    }

    // Server only functions
    public void InitializeMapInfoForServer(MapTemplate mapTemplate)
    {
        width = mapTemplate.width;
        height = mapTemplate.height;

        for (int i = 0; i < mapTemplate.tiles.Count; i++)
        {
            // Copy information from template to tile
            TileTemplate t = mapTemplate.tiles[i];
            TileInfo tile = new();
            tile.x = t.x;
            tile.y = t.y;
            tile.elevation = t.elevation;
            tile.cliffNorth = t.cliffNorth;
            tile.cliffEast = t.cliffEast;
            tile.cliffSouth = t.cliffSouth;
            tile.cliffWest = t.cliffWest;
            tile.resourceType = (TileInfo.ResourceType)t.resourceType;
            if (tile.resourceType != TileInfo.ResourceType.None)
            {
                tile.resourcesLeft = 1000;
            }
            // TODO: Implement Unit and Structure initialization

            // Add the tile with complete information to the map's list
            tiles.Add(tile);
        }
    }

    // TODO: Determine visibility of tiles by units and structures associated with the playerNum.  Apply all logic to visible tiles.
    public MapInfo CreateMapInfoForClient(int playerNum)
    {
        MapInfo clientMapInfo = new();

        clientMapInfo.width = width;
        clientMapInfo.height = height;

        // TODO: Replace this with only tiles the client should see.  For now this reveals all tiles.
        for (int i = 0; i < tiles.Count; i++)
        {
            TileInfo tile = new();
            tile.x = tiles[i].x;
            tile.y = tiles[i].y;
            tile.elevation = tiles[i].elevation;
            tile.cliffNorth = tiles[i].cliffNorth;
            tile.cliffEast = tiles[i].cliffEast;
            tile.cliffSouth = tiles[i].cliffSouth;
            tile.cliffWest = tiles[i].cliffWest;
            tile.resourceType = tiles[i].resourceType;
            tile.resourcesLeft = tiles[i].resourcesLeft;
            //tile.unit = tiles[i].unit;
            //tile.structure = tiles[i].structure;

            clientMapInfo.tiles.Add(tile);
        }

        return clientMapInfo;
    }
}
