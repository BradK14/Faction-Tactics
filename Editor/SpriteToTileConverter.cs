using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.IO;
using System.Collections.Generic;

public class SpriteToTileConverter
{
    [MenuItem("Assets/Create/Tiles From Selected Sprites")]
    public static void CreateTilesFromSelectedSprites()
    {
        Object[] selectedObjects = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);
        List<Sprite> spritesToConvert = new List<Sprite>();

        foreach (Object obj in selectedObjects)
        {
            if (obj is Sprite sprite)
            {
                spritesToConvert.Add(sprite);
            }
            else if (obj is Texture2D)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                foreach (Object subAsset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (subAsset is Sprite subSprite)
                    {
                        spritesToConvert.Add(subSprite);
                    }
                }
            }
        }

        if (spritesToConvert.Count == 0)
        {
            Debug.LogWarning("No Sprites found. Make sure your selected PNGs have Texture Type set to 'Sprite (2D and UI)'.");
            return;
        }

        foreach (Sprite sprite in spritesToConvert)
        {
            string spritePath = AssetDatabase.GetAssetPath(sprite);
            string folder = Path.GetDirectoryName(spritePath);
            string tilePath = Path.Combine(folder, sprite.name + ".asset");

            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;

            AssetDatabase.CreateAsset(tile, AssetDatabase.GenerateUniqueAssetPath(tilePath));
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Created {spritesToConvert.Count} Tile asset(s).");
    }
}