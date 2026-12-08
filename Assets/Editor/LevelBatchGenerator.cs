using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelBatchGenerator : EditorWindow
{
    private const string TEMPLATE_PATH = "Assets/Scenes/LevelTemp.unity";
    private const string SCENES_FOLDER = "Assets/Scenes";
    private const string MAIN_MENU_PATH = "Assets/Scenes/MainMenu.unity";

    private static readonly string[] LEVEL_TITLES = new string[]
    {
        "Khởi Hành",
        "Điểm Mù",
        "Bóng Ảnh",
        "Tuần Hành",
        "Chướng Ngại Đầu Tiên",

        "Con Mắt Số",
        "Âm Vang",
        "Giám Sát Kép",
        "Mạng Lưới",
        "Cướp Máy Chủ",

        "Sốc Trị Liệu",
        "Lính Gác Đôi",
        "Đếm Người",
        "Thiết Giáp",
        "Giao Thức Tiêu Diệt",

        "Lưới Laze",
        "Không Lối Thoát",
        "Mất Điện",
        "Giao Thức 0",
        "Bậc Thầy Đột Nhập",

        "Vòng Quét Âm",
        "Nhịp Giao Cắt",
        "Máy Chủ Cộng Hưởng",
        "Vành Đai Dữ Liệu",
        "Giao Thức Quét",

        "Bóng Tối Trở Lại",
        "Phá Vỡ Đội Hình",
        "Khối Thép Di Động",
        "Điểm Mù Thiết Giáp",
        "Hành Lang Quyết Định"
    };

    [MenuItem("Assets/Stealth Game/1. Tạo đủ Level02 - Level30 & Nạp Build")]
    public static void GenerateAllLevels()
    {
        if (!File.Exists(TEMPLATE_PATH))
        {
            EditorUtility.DisplayDialog(
                "Không tìm thấy file mẫu",
                $"Hãy kiểm tra lại file mẫu tại đường dẫn:\n{TEMPLATE_PATH}",
                "Đóng"
            );
            return;
        }

        int createdCount = 0;

        for (int i = 2; i <= 30; i++)
        {
            string targetPath = $"{SCENES_FOLDER}/Level{i:D2}.unity";
            if (!File.Exists(targetPath))
            {
                AssetDatabase.CopyAsset(TEMPLATE_PATH, targetPath);
                createdCount++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();

        if (File.Exists(MAIN_MENU_PATH))
        {
            buildScenes.Add(new EditorBuildSettingsScene(MAIN_MENU_PATH, true));
        }

        for (int i = 1; i <= 30; i++)
        {
            string levelPath = $"{SCENES_FOLDER}/Level{i:D2}.unity";
            if (File.Exists(levelPath))
            {
                buildScenes.Add(new EditorBuildSettingsScene(levelPath, true));
            }
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();

        EditorUtility.DisplayDialog(
            "Hoàn tất",
            $"Đã tạo mới {createdCount} màn chơi từ LevelTemp.\nĐã cập nhật tổng cộng {buildScenes.Count} Scene vào Build Settings!",
            "OK"
        );
    }

    [MenuItem("Assets/Stealth Game/2. Reset dữ liệu test (PlayerPrefs)")]
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("[Stealth Game] Đã xóa toàn bộ tiến độ và kỷ lục cũ.");
    }

    [MenuItem("Assets/Stealth Game/3. Tự động điền tên 30 màn chơi")]
    public static void ApplyAllLevelTitles()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string originalScenePath = SceneManager.GetActiveScene().path;
        int updatedCount = 0;

        for (int i = 1; i <= 30; i++)
        {
            string scenePath = $"{SCENES_FOLDER}/Level{i:D2}.unity";
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"[Stealth Game] Bỏ qua vì chưa có file: {scenePath}");
                continue;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            TextMeshProUGUI[] allTexts = Object.FindObjectsByType<TextMeshProUGUI>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

            bool foundInScene = false;
            foreach (TextMeshProUGUI tmp in allTexts)
            {
                if (tmp.gameObject.name == "LevelNameText")
                {
                    string title = (i - 1 < LEVEL_TITLES.Length) ? LEVEL_TITLES[i - 1] : $"Nhiệm vụ {i:D2}";
                    tmp.text = $"{i:D2}. {title}";
                    EditorUtility.SetDirty(tmp);
                    foundInScene = true;
                    break;
                }
            }

            if (foundInScene)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                updatedCount++;
            }
            else
            {
                Debug.LogWarning($"[Stealth Game] Không tìm thấy 'LevelNameText' trong {scenePath}");
            }
        }

        if (!string.IsNullOrEmpty(originalScenePath) && File.Exists(originalScenePath))
        {
            EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
        }

        EditorUtility.DisplayDialog(
            "Cập nhật tên màn hoàn tất",
            $"Đã đồng bộ tiêu đề chuẩn cho {updatedCount} / 30 màn chơi!",
            "OK"
        );
    }
}