// Put this file in: Assets/Editor/PlatformerSceneTemplate.cs
// Menu: Tools > Create Platformer Tilemap Scene
//
// What it does:
//  1. Imports + slices your tileset image into 16x16 sprites
//  2. Creates Tile assets in Assets/Tiles
//  3. Builds a scene with Camera + Grid + Walls + Ground layers
//  4. Paints a small sample level (floor, platforms, side walls)

using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

#pragma warning disable 618 // TextureImporter.spritesheet is marked obsolete but still works in 2022.3

public static class PlatformerSceneTemplate
{
    // ====== EDIT THESE ======
    // Where your tileset image is inside the Unity project:
    const string TexturePath = "Assets/Asset/Tilemap/Tileset.png";

    // Size of one tile in pixels (128 px image / 8 tiles = 16):
    const int TileSize = 16;

    // Which tile to use. Index counts left-to-right, then top-to-bottom,
    // starting at 0 in the TOP-LEFT corner. (Index 8 = first tile of row 2
    // on an 8-tile-wide image.)
    const int GroundTopIndex = 0;   // grass / top surface of the floor
    const int GroundFillIndex = 8;  // dirt / the tile under the top surface
    const int PlatformIndex = 1;    // floating platform tile
    const int WallIndex = 9;        // side wall tile
    // ========================

    [MenuItem("Tools/Create Platformer Tilemap Scene")]
    static void Create()
    {
        if (!File.Exists(TexturePath))
        {
            EditorUtility.DisplayDialog("Tileset not found",
                "Could not find " + TexturePath + "\n\nPut your tileset image there, or change TexturePath at the top of the script.",
                "OK");
            return;
        }

        var sprites = SliceTileset();
        if (sprites == null) return;

        Tile groundTop = MakeTile(sprites, GroundTopIndex, "GroundTop");
        Tile groundFill = MakeTile(sprites, GroundFillIndex, "GroundFill");
        Tile platform = MakeTile(sprites, PlatformIndex, "Platform");
        Tile wall = MakeTile(sprites, WallIndex, "Wall");
        if (groundTop == null || groundFill == null || platform == null || wall == null)
        {
            EditorUtility.DisplayDialog("Tile index out of range",
                "One of the tile indexes is larger than the number of tiles in your image (" + sprites.Count + " tiles). Check the indexes at the top of the script.",
                "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 7;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.4f, 0.7f, 1f);
        camGo.transform.position = new Vector3(0, 0, -10);
        camGo.AddComponent<AudioListener>();

        // Grid + layers
        var gridGo = new GameObject("Grid");
        gridGo.AddComponent<Grid>().cellSize = Vector3.one;

        Tilemap walls = CreateLayer(gridGo.transform, "Walls", 0);
        Tilemap ground = CreateLayer(gridGo.transform, "Ground", 1);

        PaintLevel(ground, walls, groundTop, groundFill, platform, wall);

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PlatformerTemplate.unity");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Created Assets/Scenes/PlatformerTemplate.unity with painted tilemaps.");
    }

    // ---------- Tileset import + slicing ----------
    static List<Sprite> SliceTileset()
    {
        // Read the real image size from the file
        var tmp = new Texture2D(2, 2);
        tmp.LoadImage(File.ReadAllBytes(TexturePath));
        int w = tmp.width, h = tmp.height;
        Object.DestroyImmediate(tmp);

        var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = TileSize;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.maxTextureSize = 2048;

        int cols = w / TileSize;
        int rows = h / TileSize;
        var meta = new List<SpriteMetaData>();
        int index = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                meta.Add(new SpriteMetaData
                {
                    name = "tile_" + index,
                    rect = new Rect(c * TileSize, h - (r + 1) * TileSize, TileSize, TileSize),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                });
                index++;
            }
        }
        importer.spritesheet = meta.ToArray();
        importer.SaveAndReimport();

        return AssetDatabase.LoadAllAssetsAtPath(TexturePath)
            .OfType<Sprite>()
            .OrderBy(s => int.Parse(s.name.Replace("tile_", "")))
            .ToList();
    }

    static Tile MakeTile(List<Sprite> sprites, int index, string name)
    {
        if (index < 0 || index >= sprites.Count) return null;

        Directory.CreateDirectory("Assets/Tiles");
        string path = "Assets/Tiles/" + name + ".asset";
        AssetDatabase.DeleteAsset(path);

        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprites[index];
        tile.colliderType = Tile.ColliderType.Grid;
        AssetDatabase.CreateAsset(tile, path);
        return tile;
    }

    // ---------- Scene building ----------
    static Tilemap CreateLayer(Transform parent, string name, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        var tilemap = go.AddComponent<Tilemap>();
        go.AddComponent<TilemapRenderer>().sortingOrder = sortingOrder;

        // Merge tile colliders into one shape so the player doesn't snag on seams
        go.AddComponent<CompositeCollider2D>();   // auto-adds Rigidbody2D
        go.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        go.AddComponent<TilemapCollider2D>().usedByComposite = true;
        return tilemap;
    }

    static void PaintLevel(Tilemap ground, Tilemap walls, Tile top, Tile fill, Tile platform, Tile wall)
    {
        // Floor: 2 tiles thick, x from -12 to 11
        for (int x = -12; x <= 11; x++)
        {
            ground.SetTile(new Vector3Int(x, -5, 0), top);
            ground.SetTile(new Vector3Int(x, -6, 0), fill);
        }

        // Floating platforms
        for (int x = -8; x <= -5; x++) ground.SetTile(new Vector3Int(x, -2, 0), platform);
        for (int x = -1; x <= 2; x++) ground.SetTile(new Vector3Int(x, 0, 0), platform);
        for (int x = 6; x <= 9; x++) ground.SetTile(new Vector3Int(x, 2, 0), platform);

        // Side walls (left and right edges of the level)
        for (int y = -6; y <= 6; y++)
        {
            walls.SetTile(new Vector3Int(-13, y, 0), wall);
            walls.SetTile(new Vector3Int(12, y, 0), wall);
        }
    }
}
