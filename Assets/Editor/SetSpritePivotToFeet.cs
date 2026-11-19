using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class SetSpritePivotToFeet
{
    const float feetOffsetPixels = 0f;
    const float alphaThreshold = 0.1f;

    [MenuItem("Tools/Sprite/Set Pivot To Feet")]
    static void Run()
    {
        Object[] textures = Selection.GetFiltered(typeof(Texture2D), SelectionMode.DeepAssets);
        int textureCount = 0;
        int spriteCount = 0;

        foreach (Object obj in textures)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null || importer.textureType != TextureImporterType.Sprite) continue;

            Texture2D readable = new Texture2D(2, 2);
            readable.LoadImage(File.ReadAllBytes(path));

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            SpriteRect[] rects = provider.GetSpriteRects();
            foreach (SpriteRect r in rects)
            {
                int lowest = FindLowestOpaqueRow(readable, r.rect);
                float y = (lowest - r.rect.y + feetOffsetPixels) / r.rect.height;
                r.alignment = SpriteAlignment.Custom;
                r.pivot = new Vector2(r.pivot.x, y);
                spriteCount++;
            }

            provider.SetSpriteRects(rects);
            provider.Apply();
            importer.SaveAndReimport();
            Object.DestroyImmediate(readable);
            textureCount++;
        }

        Debug.Log("피벗 정렬 완료: 그림 " + textureCount + "개, 컷 " + spriteCount + "개");
    }

    static int FindLowestOpaqueRow(Texture2D tex, Rect rect)
    {
        int x0 = (int)rect.x;
        int x1 = (int)(rect.x + rect.width);
        int y0 = (int)rect.y;
        int y1 = (int)(rect.y + rect.height);

        for (int y = y0; y < y1; y++)
        {
            for (int x = x0; x < x1; x++)
            {
                if (tex.GetPixel(x, y).a > alphaThreshold) return y;
            }
        }
        return y0;
    }
}