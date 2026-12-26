using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor.Animations;

// Вікно Tools: збирає NPC зі спрайт-листів і зберігає префаб з анімаціями
public class NPCGeneratorWindow : EditorWindow
{
    private GameObject _basePrefab;
    private GameObject _previewInstance;

    // Папки зі спрайт-листами
    private DefaultAsset _bodyFolder;
    private DefaultAsset _hairFolder;
    private DefaultAsset _outfitFolder;
    private DefaultAsset _legsFolder;

    // Варіанти для випадних списків
    private string[] _bodyOptions = new string[] { "None" };
    private int _selectedBodyIndex = 0;

    private string[] _hairOptions = new string[] { "None" };
    private int _selectedHairIndex = 0;

    private string[] _outfitOptions = new string[] { "None" };
    private int _selectedOutfitIndex = 0;

    private string[] _legsOptions = new string[] { "None" };
    private int _selectedLegsIndex = 0;

    // Назва файлу -> перший спрайт
    private Dictionary<string, Sprite> _bodySprites = new Dictionary<string, Sprite>();
    private Dictionary<string, Sprite> _hairSprites = new Dictionary<string, Sprite>();
    private Dictionary<string, Sprite> _outfitSprites = new Dictionary<string, Sprite>();
    private Dictionary<string, Sprite> _legsSprites = new Dictionary<string, Sprite>();

    [MenuItem("Tools/NPC Generator Studio (Auto-Scan)")]
    public static void ShowWindow()
    {
        GetWindow<NPCGeneratorWindow>("NPC Generator Studio");
    }

    private void OnGUI()
    {
        GUILayout.Label("Генератор NPC (автосканування папок)", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        _basePrefab = (GameObject)EditorGUILayout.ObjectField("Базовий префаб NPC", _basePrefab, typeof(GameObject), false);

        EditorGUILayout.Space(10);
        GUILayout.Label("Папки з частинами персонажа (спрайт-листи знайдуться самі):", EditorStyles.helpBox);

        // Вибір папок
        EditorGUI.BeginChangeCheck();
        _bodyFolder = (DefaultAsset)EditorGUILayout.ObjectField("Папка тіла (Body)", _bodyFolder, typeof(DefaultAsset), false);
        _hairFolder = (DefaultAsset)EditorGUILayout.ObjectField("Папка волосся (Hair)", _hairFolder, typeof(DefaultAsset), false);
        _outfitFolder = (DefaultAsset)EditorGUILayout.ObjectField("Папка одягу (Outfit)", _outfitFolder, typeof(DefaultAsset), false);
        _legsFolder = (DefaultAsset)EditorGUILayout.ObjectField("Папка ніг (Legs)", _legsFolder, typeof(DefaultAsset), false);

        // Папки змінилися — скануємо їх знову
        if (EditorGUI.EndChangeCheck())
        {
            RefreshAllLists();
        }

        EditorGUILayout.Space(10);
        GUILayout.Label("Вибір частин:", EditorStyles.boldLabel);

        _selectedBodyIndex = EditorGUILayout.Popup("Тіло", _selectedBodyIndex, _bodyOptions);
        _selectedHairIndex = EditorGUILayout.Popup("Волосся", _selectedHairIndex, _hairOptions);
        _selectedOutfitIndex = EditorGUILayout.Popup("Одяг", _selectedOutfitIndex, _outfitOptions);
        _selectedLegsIndex = EditorGUILayout.Popup("Ноги", _selectedLegsIndex, _legsOptions);

        EditorGUILayout.Space(20);

        if (GUILayout.Button("Оновити прев'ю", GUILayout.Height(35)))
        {
            UpdatePreview();
        }

        EditorGUILayout.Space(10);

        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("Експортувати в Prefab", GUILayout.Height(30)))
        {
            ExportPrefab();
        }
        GUI.backgroundColor = Color.white;
    }

    private void RefreshAllLists()
    {
        _bodyOptions = LoadFolderToDictionary(_bodyFolder, out _bodySprites);
        _hairOptions = LoadFolderToDictionary(_hairFolder, out _hairSprites);
        _outfitOptions = LoadFolderToDictionary(_outfitFolder, out _outfitSprites);
        _legsOptions = LoadFolderToDictionary(_legsFolder, out _legsSprites);

        _selectedBodyIndex = 0;
        _selectedHairIndex = 0;
        _selectedOutfitIndex = 0;
        _selectedLegsIndex = 0;
    }

    private string[] LoadFolderToDictionary(DefaultAsset folder, out Dictionary<string, Sprite> dict)
    {
        dict = new Dictionary<string, Sprite>();
        List<string> options = new List<string> { "None" };

        if (folder == null) return options.ToArray();

        string path = AssetDatabase.GetAssetPath(folder);
        if (!Directory.Exists(path)) return options.ToArray();

        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { path });

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (texture == null) continue;

            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            List<Sprite> sheetSprites = new List<Sprite>();

            foreach (Object sub in subAssets)
            {
                if (sub is Sprite sprite)
                {
                    sheetSprites.Add(sprite);
                }
            }

            if (sheetSprites.Count > 0)
            {
                sheetSprites.Sort((a, b) => {
                    int res = b.rect.y.CompareTo(a.rect.y);
                    if (res == 0)
                        res = a.rect.x.CompareTo(b.rect.x);
                    return res;
                });

                Sprite trueFirstSprite = sheetSprites[0];
                string sheetName = texture.name;

                if (!dict.ContainsKey(sheetName))
                {
                    dict.Add(sheetName, trueFirstSprite);
                    options.Add(sheetName);
                }
            }
        }

        return options.ToArray();
    }

    private void UpdatePreview()
    {
        if (_basePrefab == null)
        {
            EditorUtility.DisplayDialog("Помилка", "Виберіть базовий префаб NPC!", "ОК");
            return;
        }

        if (_previewInstance != null)
        {
            DestroyImmediate(_previewInstance);
        }

        _previewInstance = (GameObject)PrefabUtility.InstantiatePrefab(_basePrefab);
        _previewInstance.name = "NPC_Preview_Active";

        CleanChildAnimators(_previewInstance);

        ApplySpriteFromDict(_previewInstance, "Body", _bodyOptions[_selectedBodyIndex], _bodySprites);
        ApplySpriteFromDict(_previewInstance, "Hair", _hairOptions[_selectedHairIndex], _hairSprites);
        ApplySpriteFromDict(_previewInstance, "Outfit", _outfitOptions[_selectedOutfitIndex], _outfitSprites);
        ApplySpriteFromDict(_previewInstance, "Legs", _legsOptions[_selectedLegsIndex], _legsSprites);

        Selection.activeGameObject = _previewInstance;
        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.FrameSelected();
        }
    }

    private void CleanChildAnimators(GameObject root)
    {
        foreach (Transform child in root.transform)
        {
            Animator animator = child.GetComponent<Animator>();
            if (animator != null)
            {
                DestroyImmediate(animator);
            }
        }
    }

    private void ApplySpriteFromDict(GameObject parent, string childName, string key, Dictionary<string, Sprite> dict)
    {
        Transform childTransform = parent.transform.Find(childName);
        if (childTransform == null) return;

        SpriteRenderer sr = childTransform.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        switch (childName)
        {
            case "Body": sr.sortingOrder = 0; break;
            case "Legs": sr.sortingOrder = 1; break;
            case "Outfit": sr.sortingOrder = 2; break;
            case "Hair": sr.sortingOrder = 3; break;
        }

        if (key == "None")
        {
            sr.sprite = null;
            return;
        }

        if (dict != null && dict.ContainsKey(key))
        {
            sr.sprite = dict[key];
        }
        else
        {
            string[] guids = AssetDatabase.FindAssets($"{key} t:Sprite");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
        }
    }

    // Назва анімації та кількість її кадрів
    private struct AnimConfig
    {
        public string name;
        public int frameCount;

        public AnimConfig(string name, int frameCount)
        {
            this.name = name;
            this.frameCount = frameCount;
        }
    }

    private void ExportPrefab()
    {
        if (_previewInstance == null)
        {
            EditorUtility.DisplayDialog("Помилка", "Спочатку створіть прев'ю!", "ОК");
            return;
        }

        string folderPath = EditorUtility.SaveFolderPanel("Виберіть папку для збереження NPC", "Assets", "");
        if (string.IsNullOrEmpty(folderPath)) return;

        string relativePath = "";
        if (folderPath.StartsWith(Application.dataPath))
        {
            relativePath = "Assets" + folderPath.Substring(Application.dataPath.Length);
        }
        else
        {
            EditorUtility.DisplayDialog("Помилка", "Виберіть папку всередині Assets вашого проєкту!", "ОК");
            return;
        }

        string npcName = _previewInstance.name;

        try
        {
            // Вкажи назву й кількість кадрів кожної анімації (зверху вниз у спрайт-листі)
            AnimConfig[] animations = new AnimConfig[]
            {
                new AnimConfig("Idle", 5),       
                new AnimConfig("Walk", 8),       
                new AnimConfig("Run", 8),        
                new AnimConfig("Jump", 5),     
                new AnimConfig("Fall", 3),       
                new AnimConfig("Attack", 6),     
                new AnimConfig("Death", 10)        
            };

            int frameRate = 12;
            AnimatorController animController = null;
            Dictionary<string, AnimationClip> createdClips = new Dictionary<string, AnimationClip>();

            // Збираємо спрайти з усіх частин персонажа
            foreach (Transform child in _previewInstance.transform)
            {
                SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
                if (sr == null || sr.sprite == null) continue;

                string spritePath = AssetDatabase.GetAssetPath(sr.sprite);
                Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
                List<Sprite> sheetSprites = assets.OfType<Sprite>().ToList();

                // Пропускаємо порожні клітинки
                sheetSprites = sheetSprites.Where(s => s != null && !s.name.Contains("_EMPTY_")).ToList();

                // Порядок: зверху вниз, зліва направо
                sheetSprites.Sort((a, b) => {
                    int res = b.rect.y.CompareTo(a.rect.y);
                    if (res == 0) res = a.rect.x.CompareTo(b.rect.x);
                    return res;
                });

                if (sheetSprites.Count == 0) continue;

                int currentIndex = 0;

                // Роздаємо кадри анімаціям по черзі
                foreach (var animConfig in animations)
                {
                    if (currentIndex >= sheetSprites.Count) break;

                    int countToTake = Mathf.Min(animConfig.frameCount, sheetSprites.Count - currentIndex);
                    List<Sprite> rowSprites = sheetSprites.GetRange(currentIndex, countToTake);
                    currentIndex += countToTake;

                    string clipName = animConfig.name;

                    if (!createdClips.ContainsKey(clipName))
                    {
                        AnimationClip clip = new AnimationClip();
                        clip.frameRate = frameRate;

                        // Idle, Walk і Run зациклюємо
                        if (clipName == "Idle" || clipName == "Walk" || clipName == "Run")
                        {
                            var settings = AnimationUtility.GetAnimationClipSettings(clip);
                            settings.loopTime = true;
                            AnimationUtility.SetAnimationClipSettings(clip, settings);
                        }

                        createdClips.Add(clipName, clip);
                    }

                    AnimationClip currentClip = createdClips[clipName];

                    EditorCurveBinding binding = new EditorCurveBinding
                    {
                        type = typeof(SpriteRenderer),
                        path = child.name,
                        propertyName = "m_Sprite"
                    };

                    ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[rowSprites.Count];
                    float timePerFrame = 1f / frameRate;

                    for (int i = 0; i < rowSprites.Count; i++)
                    {
                        keyframes[i] = new ObjectReferenceKeyframe
                        {
                            time = i * timePerFrame,
                            value = rowSprites[i]
                        };
                    }

                    AnimationUtility.SetObjectReferenceCurve(currentClip, binding, keyframes);
                }
            }

            // Створюємо Animator Controller і зберігаємо кліпи
            string controllerPath = Path.Combine(relativePath, $"{npcName}_Controller.controller").Replace("\\", "/");
            animController = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            var rootStateMachine = animController.layers[0].stateMachine;

            bool isFirst = true;
            foreach (var pair in createdClips)
            {
                string clipName = pair.Key;
                AnimationClip clip = pair.Value;

                string clipPath = Path.Combine(relativePath, $"{npcName}_{clipName}.anim").Replace("\\", "/");
                AssetDatabase.CreateAsset(clip, clipPath);

                var state = rootStateMachine.AddState(clipName);
                state.motion = clip;

                if (isFirst)
                {
                    rootStateMachine.defaultState = state;
                    isFirst = false;
                }
            }

            // Прив'язуємо контролер до прев'ю
            Animator mainAnimator = _previewInstance.GetComponent<Animator>();
            if (mainAnimator == null)
            {
                mainAnimator = _previewInstance.AddComponent<Animator>();
            }
            mainAnimator.runtimeAnimatorController = animController;

            // Зберігаємо префаб
            string prefabPath = Path.Combine(relativePath, $"{npcName}.prefab").Replace("\\", "/");
            PrefabUtility.SaveAsPrefabAsset(_previewInstance, prefabPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Успіх!", $"Створено кліпів: {createdClips.Count}\nЗбережено в:\n{relativePath}", "OK");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Помилка під час експорту префаба: " + ex.Message);
        }
    }

    private void OnDisable()
    {
        if (_previewInstance != null)
        {
            DestroyImmediate(_previewInstance);
        }
    }
}
