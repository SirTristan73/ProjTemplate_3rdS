using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Вікно Tools: нарізає по сітці всі спрайт-листи в папці
public class SpriteAutoSlicer : EditorWindow
{
    private int _cellWidth = 32;
    private int _cellHeight = 32;
    private DefaultAsset _targetFolder;

    [MenuItem("Tools/Auto Sprite Slicer (Massive)")]
    public static void ShowWindow()
    {
        GetWindow<SpriteAutoSlicer>("Massive Sprite Slicer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Масова нарізка спрайтів по сітці", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        _targetFolder = (DefaultAsset)EditorGUILayout.ObjectField("Папка з текстурами", _targetFolder, typeof(DefaultAsset), false);

        EditorGUILayout.Space(10);
        GUILayout.Label("Розмір одного спрайта (у пікселях):", EditorStyles.helpBox);
        _cellWidth = EditorGUILayout.IntField("Ширина (Width)", _cellWidth);
        _cellHeight = EditorGUILayout.IntField("Висота (Height)", _cellHeight);

        EditorGUILayout.Space(20);

        if (GUILayout.Button("Нарізати ВСІ спрайт-листи в папці", GUILayout.Height(35)))
        {
            SliceAllTexturesInFolder();
        }
    }

    private void SliceAllTexturesInFolder()
    {
        if (_targetFolder == null)
        {
            EditorUtility.DisplayDialog("Помилка", "Спочатку виберіть папку з текстурами!", "ОК");
            return;
        }

        string folderPath = AssetDatabase.GetAssetPath(_targetFolder);
        if (!Directory.Exists(folderPath))
        {
            EditorUtility.DisplayDialog("Помилка", "Вибраний об'єкт не є папкою.", "ОК");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });
        if (guids.Length == 0)
        {
            EditorUtility.DisplayDialog("Увага", "У вибраній папці не знайдено текстур!", "ОК");
            return;
        }

        int processedCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (texture == null || importer == null) continue;

            // Read/Write потрібен, щоб перевіряти пікселі
            importer.isReadable = true;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = _cellWidth;
            importer.filterMode = FilterMode.Point;

            // Скидаємо стару нарізку
            importer.spritesheet = new SpriteMetaData[0];
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            List<SpriteMetaData> slices = CreateSlices(texture);
            importer.spritesheet = slices.ToArray();
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            processedCount++;
            Debug.Log($"Нарізано файл: {texture.name} (кадрів: {slices.Count})");
        }

        EditorUtility.DisplayDialog("Успіх!", $"Масову нарізку завершено!\nОброблено файлів: {processedCount}", "ОК");
    }

    // Проходимо сітку зверху вниз, зліва направо; порожні клітинки пропускаємо
    private List<SpriteMetaData> CreateSlices(Texture2D texture)
    {
        List<SpriteMetaData> slices = new List<SpriteMetaData>();
        int frameIndex = 0;

        for (int y = texture.height - _cellHeight; y >= 0; y -= _cellHeight)
        {
            for (int x = 0; x < texture.width; x += _cellWidth)
            {
                if (IsCellEmpty(texture, x, y, _cellWidth, _cellHeight)) continue;

                slices.Add(new SpriteMetaData
                {
                    name = $"{texture.name}_{frameIndex}",
                    rect = new Rect(x, y, _cellWidth, _cellHeight),
                    alignment = (int)SpriteAlignment.Center
                });
                frameIndex++;
            }
        }

        return slices;
    }

    // Клітинка порожня, якщо всі її пікселі прозорі
    private bool IsCellEmpty(Texture2D texture, int startX, int startY, int width, int height)
    {
        try
        {
            foreach (Color pixel in texture.GetPixels(startX, startY, width, height))
            {
                if (pixel.a > 0.01f) return false;
            }
        }
        catch
        {
            return false;
        }
        return true;
    }
}
