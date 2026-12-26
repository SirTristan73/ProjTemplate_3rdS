using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Вікно Tools: створює .anim кліп із нарізаного спрайт-листа
public class AnimationAutoGenerator : EditorWindow
{
    private Texture2D _spriteSheet;
    private string _targetChildName = "Outfit"; // Шар персонажа: Body, Hair, Outfit або Legs
    private string _animationName = "Idle";
    private int _frameRate = 12;

    [MenuItem("Tools/Auto Animation Generator")]
    public static void ShowWindow()
    {
        GetWindow<AnimationAutoGenerator>("Auto Animator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Автогенератор кліпів анімації", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        _spriteSheet = (Texture2D)EditorGUILayout.ObjectField("Спрайт-лист (Texture2D)", _spriteSheet, typeof(Texture2D), false);
        _targetChildName = EditorGUILayout.TextField("Назва шару (Body/Hair/Outfit/Legs)", _targetChildName);
        _animationName = EditorGUILayout.TextField("Назва анімації (Idle/Walk)", _animationName);
        _frameRate = EditorGUILayout.IntField("Frame Rate (кадрів/с)", _frameRate);

        EditorGUILayout.Space(15);

        if (GUILayout.Button("Згенерувати .anim кліп", GUILayout.Height(35)))
        {
            GenerateAnimationClip();
        }
    }

    private void GenerateAnimationClip()
    {
        if (_spriteSheet == null)
        {
            EditorUtility.DisplayDialog("Помилка", "Перетягніть спрайт-лист!", "ОК");
            return;
        }

        List<Sprite> sprites = LoadSortedSprites(_spriteSheet);
        if (sprites.Count == 0)
        {
            EditorUtility.DisplayDialog("Помилка", "У цьому файлі немає нарізаних спрайтів! Наріжте його через Sprite Editor.", "ОК");
            return;
        }

        AnimationClip clip = new AnimationClip();
        clip.frameRate = _frameRate;

        // Прив'язка до SpriteRenderer дочірнього об'єкта
        EditorCurveBinding binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = _targetChildName,
            propertyName = "m_Sprite"
        };

        // Один спрайт — один ключовий кадр
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Count];
        float timePerFrame = 1f / _frameRate;
        for (int i = 0; i < sprites.Count; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe
            {
                time = i * timePerFrame,
                value = sprites[i]
            };
        }
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

        string savePath = EditorUtility.SaveFilePanelInProject("Зберегти кліп", $"{_spriteSheet.name}_{_animationName}", "anim", "Виберіть папку для збереження");
        if (!string.IsNullOrEmpty(savePath))
        {
            AssetDatabase.CreateAsset(clip, savePath);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Успіх!", $"Кліп анімації створено:\n{savePath}", "ОК");
        }
    }

    // Спрайти в порядку нарізки: зверху вниз, зліва направо
    private static List<Sprite> LoadSortedSprites(Texture2D texture)
    {
        string path = AssetDatabase.GetAssetPath(texture);
        List<Sprite> sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToList();
        sprites.Sort((a, b) =>
        {
            int result = b.rect.y.CompareTo(a.rect.y);
            return result != 0 ? result : a.rect.x.CompareTo(b.rect.x);
        });
        return sprites;
    }
}
