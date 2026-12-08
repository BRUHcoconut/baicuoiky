using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelWorkflowTools : EditorWindow
{
    private const string SCENES_FOLDER = "Assets/Scenes";
    private const string MAIN_MENU_PATH = "Assets/Scenes/MainMenu.unity";

    [MenuItem("Assets/Stealth Game/Chuyển Scene/Màn kế tiếp &n")]
    public static void OpenNextLevel()
    {
        SwitchLevelByOffset(1);
    }

    [MenuItem("Assets/Stealth Game/Chuyển Scene/Màn trước đó &p")]
    public static void OpenPreviousLevel()
    {
        SwitchLevelByOffset(-1);
    }

    [MenuItem("Assets/Stealth Game/Chuyển Scene/Mở MainMenu &m")]
    public static void OpenMainMenu()
    {
        if (!File.Exists(MAIN_MENU_PATH)) return;
        AutoSaveIfLevelScene();
        EditorSceneManager.OpenScene(MAIN_MENU_PATH, OpenSceneMode.Single);
    }

    private static void SwitchLevelByOffset(int offset)
    {
        Scene currentScene = SceneManager.GetActiveScene();
        Match match = Regex.Match(currentScene.name, @"^Level(\d{2})$");

        int targetLevel = 1;
        if (match.Success)
        {
            int currentNum = int.Parse(match.Groups[1].Value);
            targetLevel = Mathf.Clamp(currentNum + offset, 1, 30);
            if (targetLevel == currentNum)
            {
                Debug.Log($"[Stealth Game] Đang ở giới hạn màn {targetLevel:D2}.");
                return;
            }
        }

        string targetPath = $"{SCENES_FOLDER}/Level{targetLevel:D2}.unity";
        if (!File.Exists(targetPath))
        {
            Debug.LogWarning($"[Stealth Game] Không tìm thấy file: {targetPath}");
            return;
        }

        AutoSaveIfLevelScene();
        EditorSceneManager.OpenScene(targetPath, OpenSceneMode.Single);
        Debug.Log($"[Stealth Game] Đã chuyển sang Level{targetLevel:D2}");
    }

    private static void AutoSaveIfLevelScene()
    {
        Scene active = SceneManager.GetActiveScene();
        if (active.isDirty && active.path.StartsWith(SCENES_FOLDER))
        {
            EditorSceneManager.SaveScene(active);
        }
    }

    private class LevelRowData
    {
        public int levelNum;
        public string scenePath;
        public string displayTitle;
        public float timeLimit;
        public float originalTimeLimit;
        public bool enableTutorial;
        public bool originalTutorial;
        public bool hasGameManager;
        public bool hasExit;
    }

    private List<LevelRowData> rows = new List<LevelRowData>();
    private Vector2 scrollPos;

    [MenuItem("Assets/Stealth Game/Bảng chỉnh thông số 30 màn")]
    public static void ShowBalanceWindow()
    {
        LevelWorkflowTools window = GetWindow<LevelWorkflowTools>("Thông số 30 Màn");
        window.minSize = new Vector2(680, 520);
        window.ScanAllLevels();
    }

    private void ScanAllLevels()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string originalScenePath = SceneManager.GetActiveScene().path;
        rows.Clear();

        for (int i = 1; i <= 30; i++)
        {
            string path = $"{SCENES_FOLDER}/Level{i:D2}.unity";
            if (!File.Exists(path)) continue;

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            GameManager gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
            GameObject exitObj = GameObject.Find("Exit");

            string title = $"Level{i:D2}";
            TextMeshProUGUI[] tmps = Object.FindObjectsByType<TextMeshProUGUI>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );
            foreach (var tmp in tmps)
            {
                if (tmp.gameObject.name == "LevelNameText")
                {
                    title = tmp.text;
                    break;
                }
            }

            float timeVal = gm != null ? gm.levelTimeLimit : 60f;
            bool tutVal = gm != null && gm.enableTutorial;

            rows.Add(new LevelRowData
            {
                levelNum = i,
                scenePath = path,
                displayTitle = title,
                timeLimit = timeVal,
                originalTimeLimit = timeVal,
                enableTutorial = tutVal,
                originalTutorial = tutVal,
                hasGameManager = gm != null,
                hasExit = exitObj != null
            });
        }

        if (!string.IsNullOrEmpty(originalScenePath) && File.Exists(originalScenePath))
        {
            EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
        }
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(6);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("1. Quét lại 30 màn", GUILayout.Height(28)))
        {
            ScanAllLevels();
        }
        if (GUILayout.Button("Gán nhanh Time theo Chapter", GUILayout.Height(28)))
        {
            ApplyChapterTimePresets();
        }
        if (GUILayout.Button("Chỉ bật Tutorial ở L01", GUILayout.Height(28)))
        {
            foreach (var r in rows)
                r.enableTutorial = (r.levelNum == 1);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(6);

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        GUILayout.Label("Scene", EditorStyles.boldLabel, GUILayout.Width(75));
        GUILayout.Label("Tên hiển thị (HUD)", EditorStyles.boldLabel, GUILayout.Width(220));
        GUILayout.Label("Time Limit (giây)", EditorStyles.boldLabel, GUILayout.Width(115));
        GUILayout.Label("Tutorial", EditorStyles.boldLabel, GUILayout.Width(65));
        GUILayout.Label("Kiểm tra", EditorStyles.boldLabel, GUILayout.Width(100));
        GUILayout.Label("Mở nhanh", EditorStyles.boldLabel, GUILayout.Width(65));
        EditorGUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        foreach (var r in rows)
        {
            bool isModified = !Mathf.Approximately(r.timeLimit, r.originalTimeLimit)
                              || r.enableTutorial != r.originalTutorial;

            EditorGUILayout.BeginHorizontal();

            GUILayout.Label(isModified ? $"* Level{r.levelNum:D2}" : $"Level{r.levelNum:D2}", GUILayout.Width(75));
            GUILayout.Label(r.displayTitle, GUILayout.Width(220));
            r.timeLimit = Mathf.Max(10f, EditorGUILayout.FloatField(r.timeLimit, GUILayout.Width(100)));
            GUILayout.Space(15);
            r.enableTutorial = EditorGUILayout.Toggle(r.enableTutorial, GUILayout.Width(50));
            GUILayout.Space(15);

            string status = (r.hasGameManager && r.hasExit) ? "OK" : "Thiếu Obj!";
            GUILayout.Label(status, GUILayout.Width(100));

            if (GUILayout.Button("Mở", GUILayout.Width(55)))
            {
                AutoSaveIfLevelScene();
                EditorSceneManager.OpenScene(r.scenePath, OpenSceneMode.Single);
            }

            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(6);
        GUI.backgroundColor = new Color(0.44f, 0.97f, 0.87f);
        if (GUILayout.Button("2. LƯU THAY ĐỔI VÀO CÁC SCENE ĐÃ SỬA", GUILayout.Height(36)))
        {
            SaveModifiedLevels();
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.Space(4);
    }

    private void ApplyChapterTimePresets()
    {
        foreach (var r in rows)
        {
            if (r.levelNum <= 5) r.timeLimit = 60f;
            else if (r.levelNum <= 10) r.timeLimit = 90f;
            else if (r.levelNum <= 15) r.timeLimit = 120f;
            else if (r.levelNum <= 20) r.timeLimit = 150f;
            else if (r.levelNum <= 25) r.timeLimit = 180f;
            else r.timeLimit = 210f;
        }
    }

    private void SaveModifiedLevels()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string originalScenePath = SceneManager.GetActiveScene().path;
        int savedCount = 0;

        foreach (var r in rows)
        {
            bool isModified = !Mathf.Approximately(r.timeLimit, r.originalTimeLimit)
                              || r.enableTutorial != r.originalTutorial;
            if (!isModified) continue;

            Scene scene = EditorSceneManager.OpenScene(r.scenePath, OpenSceneMode.Single);
            GameManager gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);

            if (gm != null)
            {
                Undo.RecordObject(gm, "Update Level Balance");
                gm.levelTimeLimit = r.timeLimit;
                gm.enableTutorial = r.enableTutorial;
                EditorUtility.SetDirty(gm);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);

                r.originalTimeLimit = r.timeLimit;
                r.originalTutorial = r.enableTutorial;
                savedCount++;
            }
        }

        if (!string.IsNullOrEmpty(originalScenePath) && File.Exists(originalScenePath))
        {
            EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
        }

        EditorUtility.DisplayDialog("Hoàn tất", $"Đã lưu thông số mới vào {savedCount} màn chơi!", "OK");
    }
}