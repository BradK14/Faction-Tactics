using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileDictionaryCreator
{
    [MenuItem("Assets/Create/Tile Dictionary from selected Tiles")]
    public static void CreateTileDictionary()
    {
        // Get all selected objects
        Object[] selectedObjects = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);

        // Sift out all tiles from selected objects
        List<Tile> tiles = new();
        foreach (Object obj in selectedObjects)
        {
            if (obj is Tile tile)
            {
                tiles.Add(tile);
            }
        }

        // End function if no tiles were selected
        if (tiles.Count == 0)
        {
            Debug.LogWarning("No Tiles selected.");
            return;
        }


        TileDictionary tileDictionary = ScriptableObject.CreateInstance<TileDictionary>();
        foreach (Tile tile in tiles)
        {
            //tile.sprite = sprite;
            tileDictionary[Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(tile))] = tile;
        }

        // Create a name and path for the completed dictionary
        string safeName = "NewTileDictionary";
        string tilePath = AssetDatabase.GetAssetPath(tiles[0]);  // Send completed dictionary to wherever the first tile was found
        string saveFolder = Path.GetDirectoryName(tilePath);
        string savePath = Path.Combine(saveFolder, safeName + ".asset");
        savePath = AssetDatabase.GenerateUniqueAssetPath(savePath);

        // Save the dictionary to the path created
        AssetDatabase.CreateAsset(tileDictionary, savePath);
        AssetDatabase.SaveAssets();
    }
}
