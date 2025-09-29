using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;
using System.IO;

public class TMpFfontFromSprites : MonoBehaviour
{
    [MenuItem("Tools/TMP/Create Sprite Font from Sprites (A-Z)")]
    public static void CreateSpriteFontAsset()
    {
        // Step 1: Select folder containing A-Z sprites
        string folderPath = EditorUtility.OpenFolderPanel("Select Folder with Letter Sprites (A-Z)", "Assets", "");

        if (string.IsNullOrEmpty(folderPath))
        {
            Debug.LogWarning("No folder selected.");
            return;
        }

        // Convert absolute path to relative path
        string relativePath = "Assets" + folderPath.Substring(Application.dataPath.Length);

        // Load all sprites in the folder
        string[] spritePaths = Directory.GetFiles(relativePath, "*.png");
        List<Sprite> sprites = new List<Sprite>();

        foreach (string path in spritePaths)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null)
                sprites.Add(sprite);
        }

        if (sprites.Count == 0)
        {
            Debug.LogError("No sprites found in the selected folder.");
            return;
        }

        // Step 2: Create TMP Sprite Asset
        TMP_SpriteAsset spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
        spriteAsset.name = "SpriteFontTMP";

        //spriteAsset.spriteCharacterTable = new List<TMP_SpriteCharacter>();
        //spriteAsset.spriteGlyphTable = new List<TMP_SpriteGlyph>();
        spriteAsset.spriteSheet = sprites[0].texture; // Reference texture (used internally)

        uint index = 0;

        foreach (var sprite in sprites)
        {
            string name = sprite.name.ToUpper();

            if (name.Length != 1 || name[0] < 'A' || name[0] > 'Z')
            {
                Debug.LogWarning($"Skipping invalid sprite name: {name}");
                continue;
            }

            uint unicode = name[0]; // 'A' → 65

            TMP_SpriteGlyph glyph = new TMP_SpriteGlyph
            {
                index = index,
                sprite = sprite,
                //metrics = new GlyphMetrics(sprite.rect.width, sprite.rect.height, 0, 0, sprite.rect.width),
                //glyphRect = new GlyphRect((int)sprite.rect.x, (int)sprite.rect.y, (int)sprite.rect.width, (int)sprite.rect.height),
                scale = 1f
            };

            TMP_SpriteCharacter character = new TMP_SpriteCharacter(unicode, glyph)
            {
                name = name
            };

            spriteAsset.spriteGlyphTable.Add(glyph);
            spriteAsset.spriteCharacterTable.Add(character);

            index++;
        }

        // Step 3: Save asset
        string assetPath = "Assets/SpriteFontTMP.asset";
        AssetDatabase.CreateAsset(spriteAsset, assetPath);
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = spriteAsset;

        Debug.Log("✅ TMP Sprite Font created at: " + assetPath);
    }
}

