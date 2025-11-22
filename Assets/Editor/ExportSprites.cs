
using UnityEngine;
using UnityEditor;
using System.IO;

public class ExportSprites : MonoBehaviour
{
    [MenuItem("Tools/Export Sprites from SpriteSheet")]
    public static void ExportAllSprites()
    {
        // Выберите спрайт-лист в Project
        Object selected = Selection.activeObject;
        if (selected == null)
        {
            Debug.LogError("No sprite sheet selected!");
            return;
        }

        string assetPath = AssetDatabase.GetAssetPath(selected);
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);

        if (texture == null)
        {
            Debug.LogError("Selected asset is not a texture!");
            return;
        }

        // Получаем все спрайты из этого текстурного файла
        Object[] sprites = AssetDatabase.LoadAllAssetsAtPath(assetPath);

        foreach (Object obj in sprites)
        {
            if (obj is Sprite sprite)
            {
                // Создаём путь для экспорта
                string exportPath = Path.Combine(
                    Path.GetDirectoryName(assetPath),
                    sprite.name + ".png"
                );

                // Экспортируем
                ExportSpriteAsPNG(sprite, exportPath);
            }
        }

        Debug.Log("✅ All sprites exported successfully!");
    }

    private static void ExportSpriteAsPNG(Sprite sprite, string path)
    {
        // Получаем текстуру спрайта
        Texture2D texture = sprite.texture;

        // Получаем прямоугольник спрайта в текстуре
        Rect rect = sprite.rect;

        // Создаём новую текстуру с размером спрайта
        Texture2D newTex = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
        Color[] pixels = texture.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
        newTex.SetPixels(pixels);
        newTex.Apply();

        // Сохраняем как PNG
        byte[] bytes = newTex.EncodeToPNG();
        File.WriteAllBytes(path, bytes);

        // Освобождаем память
        DestroyImmediate(newTex);

        Debug.Log($"Exported: {path}");
    }
} 