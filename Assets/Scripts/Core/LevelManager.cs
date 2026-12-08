using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public const int TotalLevels = 30;
    public const int MaxPlayableLevels = 15;
    public const int TotalChapters = 6;
    public const int LevelsPerChapter = 5;

    private const string UnlockKeyPrefix = "DotNhap_Level_Unlocked_";
    private const string BestTimeKeyPrefix = "DotNhap_Level_BestTime_";

    public static LevelManager Instance { get; private set; }

    [Serializable]
    public class LevelData
    {
        public string levelId;
        public string levelName;
        public string sceneName;
        [Range(1, TotalChapters)]
        public int chapter = 1;
    }

    [Header("Danh sách 30 màn chơi chia 6 Chương (Level_01 - Level_30)")]
    public List<LevelData> levels = new List<LevelData>();

    [Header("Testing / Bảo vệ đồ án")]
    [Tooltip("Tick để tạm thời mở khóa toàn bộ 30 màn (L01 - L30) phục vụ test khi bảo vệ đồ án.")]
    public bool unlockAllLevelsForTesting = false;

    [Header("Cấu hình chuyển màn")]
    [Tooltip("Bật để chặn mở các màn chưa được mở khóa (khi không bật chế độ Test).")]
    public bool enforceUnlockCheck = true;

    [Tooltip("Tên Scene quay về khi hoàn thành màn cuối (Level_30) hoặc về Menu.")]
    public string mainMenuSceneName = "MainMenu";

    [SerializeField]
    private int currentLevelIndex = 0;

    public int CurrentLevelIndex => currentLevelIndex;

    private static readonly string[] DefaultLevelNames =
    {
        "L01 - Huấn luyện",
        "L02 - Điểm Mù",
        "L03 - Bóng Ảnh",
        "L04 - Tuần Hành",
        "L05 - Chướng Ngại Đầu Tiên",
        "L06 - Con Mắt Số",
        "L07 - Âm Vang",
        "L08 - Giao Thức Đôi",
        "L09 - Mã Khóa Kép",
        "L10 - Tín Hiệu Tổng",
        "L11 - Bóng Lưng",
        "L12 - Cặp Đôi Tuần Tra",
        "L13 - Dọn Dẹp Dấu Vết",
        "L14 - Giáp Nặng",
        "L15 - Phá Vòng Vây",
        "L16 - Hành Lang Tĩnh Lặng",
        "L17 - Mảnh Dữ Liệu",
        "L18 - Điểm Giao Cắt",
        "L19 - Giải Mã Cuối",
        "L20 - Đột Nhập Tối Hậu",
        "L21 - Vòng Quét Âm",
        "L22 - Nhịp Giao Cắt",
        "L23 - Máy Chủ Cộng Hưởng",
        "L24 - Vành Đai Dữ Liệu",
        "L25 - Giao Thức Quét",
        "L26 - Bóng Tối Trở Lại",
        "L27 - Phá Vỡ Đội Hình",
        "L28 - Khối Thép Di Động",
        "L29 - Điểm Mù Thiết Giáp",
        "L30 - Hành Lang Quyết Định"
    };

    private static readonly string[] DefaultChapterNames =
    {
        "CHƯƠNG 1: ĐỘT NHẬP CƠ BẢN",
        "CHƯƠNG 2: CẢM BIẾN & ÂM THANH",
        "CHƯƠNG 3: AN NINH NÂNG CAO",
        "CHƯƠNG 4: BẪY & MẤT ĐIỆN",
        "CHƯƠNG 5: PHÁO ĐÀI DỮ LIỆU",
        "CHƯƠNG 6: TÂM ĐIỂM HỆ THỐNG"
    };

    private void Reset()
    {
        PopulateDefaultLevels();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (levels == null || levels.Count < TotalLevels)
        {
            PopulateDefaultLevels();
        }

        UnlockLevel(0);
        SyncCurrentLevelFromActiveScene();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SyncCurrentLevelFromActiveScene(scene.name);
    }

    private void SyncCurrentLevelFromActiveScene(string sceneName = null)
    {
        string activeName = string.IsNullOrEmpty(sceneName)
            ? SceneManager.GetActiveScene().name
            : sceneName;

        for (int i = 0; i < levels.Count; i++)
        {
            if (string.Equals(levels[i].sceneName, activeName, StringComparison.Ordinal))
            {
                currentLevelIndex = i;
                break;
            }
        }
    }

    [ContextMenu("Khởi tạo mặc định 30 màn (Level_01 - Level_30)")]
    public void PopulateDefaultLevels()
    {
        levels = new List<LevelData>(TotalLevels);
        for (int i = 0; i < TotalLevels; i++)
        {
            int num = i + 1;
            int chapterNum = (i / LevelsPerChapter) + 1;
            string id = $"L{num:00}";
            string scene = $"Level_{num:00}";
            string title = i < DefaultLevelNames.Length ? DefaultLevelNames[i] : $"{id} - Nhiệm vụ {num:00}";

            levels.Add(new LevelData
            {
                levelId = id,
                levelName = title,
                sceneName = scene,
                chapter = chapterNum
            });
        }
    }

    public LevelData GetLevelData(int index)
    {
        if (index < 0 || index >= levels.Count) return null;
        return levels[index];
    }

    public List<LevelData> GetLevelsInChapter(int chapterNumber)
    {
        List<LevelData> result = new List<LevelData>(LevelsPerChapter);
        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i].chapter == chapterNumber)
            {
                result.Add(levels[i]);
            }
        }
        return result;
    }

    public string GetChapterTitle(int chapterIndex)
    {
        if (chapterIndex < 0 || chapterIndex >= DefaultChapterNames.Length)
        {
            return $"CHƯƠNG {chapterIndex + 1}";
        }
        return DefaultChapterNames[chapterIndex];
    }

    public bool IsLevelUnlocked(int index)
{
    if (index < 0 || index >= MaxPlayableLevels) return false;
    if (unlockAllLevelsForTesting || index == 0) return true;

    return PlayerPrefs.GetInt(UnlockKeyPrefix + index, 0) == 1;
}

public void UnlockLevel(int index)
{
    if (index < 0 || index >= MaxPlayableLevels) return;

    PlayerPrefs.SetInt(UnlockKeyPrefix + index, 1);
    PlayerPrefs.Save();
}

    public float GetBestTime(int index)
    {
        if (index < 0 || index >= levels.Count) return -1f;
        return PlayerPrefs.GetFloat(BestTimeKeyPrefix + index, -1f);
    }

    public bool TrySaveBestTime(int index, float clearTime)
    {
        if (index < 0 || index >= levels.Count || clearTime <= 0f) return false;

        float previousBest = GetBestTime(index);
        if (previousBest < 0f || clearTime < previousBest)
        {
            PlayerPrefs.SetFloat(BestTimeKeyPrefix + index, clearTime);
            PlayerPrefs.Save();
            return true;
        }

        return false;
    }

    public void CompleteLevel(int index, float clearTime)
    {
        if (index < 0 || index >= levels.Count) return;

        TrySaveBestTime(index, clearTime);

        int nextIndex = index + 1;
        if (nextIndex < levels.Count)
        {
            UnlockLevel(nextIndex);
        }
    }

    public void CompleteCurrentLevel(float clearTime)
    {
        CompleteLevel(currentLevelIndex, clearTime);
    }

    public void LoadLevel(int index)
{
    if (index < 0 || index >= MaxPlayableLevels)
    {
        Debug.LogWarning($"[LevelManager] Màn {index + 1:00} chưa mở trong phiên bản này.");
        return;
    }

    if (!unlockAllLevelsForTesting && enforceUnlockCheck && !IsLevelUnlocked(index))
    {
        Debug.LogWarning($"[LevelManager] Màn {levels[index].levelId} chưa được mở khóa.");
        return;
    }

    string targetScene = levels[index].sceneName;
    if (string.IsNullOrEmpty(targetScene) || !Application.CanStreamedLevelBeLoaded(targetScene))
    {
        Debug.LogWarning($"[LevelManager] Scene '{targetScene}' chưa được thêm vào Build Settings.");
        return;
    }

    currentLevelIndex = index;
    Time.timeScale = 1f;
    SceneManager.LoadScene(targetScene);
}
public void NextLevel()
{
    int nextIndex = currentLevelIndex + 1;
    if (nextIndex < MaxPlayableLevels)
    {
        UnlockLevel(nextIndex);
        LoadLevel(nextIndex);
        return;
    }

    Time.timeScale = 1f;
    if (!string.IsNullOrEmpty(mainMenuSceneName) && Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}

    [ContextMenu("Mở khóa toàn bộ 15 màn đầu (Lưu PlayerPrefs)")]
public void UnlockAllLevels()
{
    for (int i = 0; i < MaxPlayableLevels; i++)
    {
        PlayerPrefs.SetInt(UnlockKeyPrefix + i, 1);
    }
    PlayerPrefs.Save();
}

    [ContextMenu("Xóa toàn bộ tiến độ & Best Time")]
    public void ResetAllProgress()
    {
        for (int i = 0; i < TotalLevels; i++)
        {
            PlayerPrefs.DeleteKey(UnlockKeyPrefix + i);
            PlayerPrefs.DeleteKey(BestTimeKeyPrefix + i);
        }
        UnlockLevel(0);
    }
}