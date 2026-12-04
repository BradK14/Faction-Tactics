using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public struct NetTileInfo : INetworkSerializable
{
    private int x;
    private int y;
    private bool visible;
    private bool seen;
    private int elevation;
    private bool cliffNorth;
    private bool cliffEast;
    private bool cliffSouth;
    private bool cliffWest;
    private TileInfo.ResourceType resourceType;
    private int resourcesLeft;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref x);
        serializer.SerializeValue(ref y);
        serializer.SerializeValue(ref visible);
        serializer.SerializeValue(ref seen);
        serializer.SerializeValue(ref elevation);
        serializer.SerializeValue(ref cliffNorth);
        serializer.SerializeValue(ref cliffEast);
        serializer.SerializeValue(ref cliffSouth);
        serializer.SerializeValue(ref cliffWest);
        serializer.SerializeValue(ref resourceType);
        serializer.SerializeValue(ref resourcesLeft);
    }

    public void SetInfo(TileInfo tile)
    {
        x = tile.x;
        y = tile.y;
        visible = tile.visible;
        seen = tile.seen;
        elevation = tile.elevation;
        cliffNorth = tile.cliffNorth;
        cliffEast = tile.cliffEast;
        cliffSouth = tile.cliffSouth;
        cliffWest = tile.cliffWest;
        resourceType = tile.resourceType;
        resourcesLeft = tile.resourcesLeft;
    }

    public void CopyInfo(TileInfo tile)
    {
        tile.x = x;
        tile.y = y;
        tile.visible = visible;
        tile.seen = seen;
        tile.elevation = elevation;
        tile.cliffNorth = cliffNorth;
        tile.cliffEast = cliffEast;
        tile.cliffSouth = cliffSouth;
        tile.cliffWest = cliffWest;
        tile.resourceType = resourceType;
        tile.resourcesLeft = resourcesLeft;
    }
}

public struct NetMapInfo : INetworkSerializable
{
    private int width;
    private int height;

    private NetTileInfo[] tiles;
     
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref width);
        serializer.SerializeValue(ref height);

        // Create and save a local length for the tiles array
        int length = 0;
        if (!serializer.IsReader)
        {
            length = tiles != null ? tiles.Length : 0;
        }
        serializer.SerializeValue(ref length);  // Send or recieve the correct length of the array

        // If recieving, set initialize the tiles array with the recieved length value
        if (serializer.IsReader)
        {
            tiles = new NetTileInfo[length];
        }

        // Serialize the tiles
        for (int i = 0; i < length; i++)
        {
            serializer.SerializeValue(ref tiles[i]);
        }
    }

    public void SetInfo(MapInfo map)
    {
        width = map.width;
        height = map.height;

        tiles = new NetTileInfo[map.tiles.Count];
        for (int i = 0; i < map.tiles.Count; i++)
        {
            NetTileInfo tile = new();
            tile.SetInfo(map.tiles[i]);
            tiles[i] = tile;
        }
    }

    public void CopyToNewMapInfo(MapInfo map)
    {
        map.width = width;
        map.height = height;

        for (int i = 0; i < tiles.Length; i++)
        {
            TileInfo tile = new();
            tiles[i].CopyInfo(tile);
            map.tiles.Add(tile);
        }
    }

    public void UpdateMapInfo(MapInfo map)
    {
        for (int i = 0; i < map.tiles.Count; i++)
        {
            tiles[i].CopyInfo(map.tiles[i]);
        }
    }
}
