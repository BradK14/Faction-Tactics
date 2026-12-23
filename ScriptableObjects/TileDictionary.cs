using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileDictionary : ScriptableObject
{
    // Key value pair to be used in the dictionary
    [Serializable]
    private struct Pair
    {
        public string key;
        public Tile val;
    }

    // Variables
    [SerializeField] private List<Pair> tilePairList = new();  // This is used to fill values outside run time
    public Dictionary<string, Tile> tiles = new();  // This is the dictionary itself

    // This is to skip the step of typing in .tiles
    public Tile this[string key]
    {
        get
        {
            return tiles.TryGetValue(key, out Tile tile) ? tile : null;
        }
        set
        {
            tiles[key] = value;
        }
    }

    // Use this function immediately upon grabbing this object from memory to fill the dictionary
    public void InitializeDictionary()
    {
        foreach (Pair p in tilePairList)
        {
            tiles[p.key] = p.val;
        }
    }

    // Editor only function
    public void AddTileInEditor(string key, Tile val)
    {
        Pair p = new();
        p.key = key;
        p.val = val;
        tilePairList.Add(p);
    }
}
