using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileDictionary : ScriptableObject
{
    public Dictionary<string, Tile> _tiles = new();

    public Tile this[string key]
    {
        get
        {
            return _tiles.TryGetValue(key, out Tile tile) ? tile : null;
        }
        set
        {
            _tiles[key] = value;
        }
    }
}
