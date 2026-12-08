using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Countdown Timer")]
    [Tooltip("Tổng thời gian của màn chơi (giây).")]
    [Min(1f)]
    public float levelTimeLimit = 60f;

    [Tooltip("Ngưỡng giây cuối để đổi màu chữ đồng hồ sang màu cảnh báo.")]
    [Min(0f)]
    public float warningThreshold = 10f;

    [Tooltip("Hiển thị thêm phần trăm giây (mm:ss:ff). Tắt sẽ hiển thị mm:ss.")]
    public bool showMilliseconds = false;

    public Color normalTimerColor = Color.white;
    public Color warningTimerColor = Color.red;

    [Header("Timer UI (Canvas)")]
    public TextMeshProUGUI timerText;

    [Header("Popup Hướng Dẫn (Canvas)")]
    public GameObject popupPanel;
    public TextMeshProUGUI popupText;

    [Header("End & Pause Screens (Canvas)")]
    public GameObject winPanel;
    public TextMeshProUGUI winTimeText;
    public TextMeshProUGUI winBestTimeText;

    public GameObject losePanel;
    public TextMeshProUGUI loseReasonText;

    public GameObject pausePanel;
    public KeyCode pauseKey = KeyCode.Escape;

    [Header("Tutorial Mode (Chỉ bật ở L01)")]
    [Tooltip("Bật để kích hoạt chuỗi hướng dẫn từng bước như TutorialManager cũ.")]
    public bool enableTutorial = false;
    public GameObject floorTextMove;
    public GameObject crateTextHide;
    public GameObject floorTextDodge;
    public GameObject exitTextGoal;

    [Header("References")]
    public PlayerController player;

    private float remainingTime;
    private bool isGameActive = true;
    private bool isPaused = false;
    private bool isPopupActive = false;
    private int currentTutorialStep = 0;
    private Coroutine popupCoroutine;

    public bool IsGameActive => isGameActive;
    public bool IsPaused => isPaused;
    public float RemainingTime => remainingTime;
    public float ElapsedTime => Mathf.Max(0f, levelTimeLimit - remainingTime);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.StopHackLoop();
        AudioManager.Instance?.SetHiddenAudioState(false);
        remainingTime = levelTimeLimit;
        isGameActive = true;
        isPaused = false;
        isPopupActive = false;

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (popupPanel != null) popupPanel.SetActive(false);

        if (floorTextMove != null) floorTextMove.SetActive(false);
        if (crateTextHide != null) crateTextHide.SetActive(false);
        if (floorTextDodge != null) floorTextDodge.SetActive(false);
        if (exitTextGoal != null) exitTextGoal.SetActive(false);

        UpdateTimerDisplay();

        if (enableTutorial)
        {
            ShowStep0_Move();
        }
    }

    private void Update()
    {
        if (isGameActive && Input.GetKeyDown(pauseKey))
        {
            TogglePause();
        }

        if (enableTutorial && currentTutorialStep == 0 && isPopupActive)
        {
            if (Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f)
            {
                ClosePopup();
                if (floorTextMove != null) floorTextMove.SetActive(true);
                currentTutorialStep = 1;
            }
        }

        if (!isGameActive || isPaused || Time.timeScale <= 0f)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerDisplay();
            TriggerGameOver("Hết thời gian!");
            return;
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        float displayTime = Mathf.Max(0f, remainingTime);
        timerText.text = FormatTime(displayTime, showMilliseconds);
        timerText.color = displayTime <= warningThreshold ? warningTimerColor : normalTimerColor;
    }

    public static string FormatTime(float timeSeconds, bool includeMilliseconds)
    {
        float clamped = Mathf.Max(0f, timeSeconds);
        int minutes = Mathf.FloorToInt(clamped / 60f);
        int seconds = Mathf.FloorToInt(clamped % 60f);

        if (includeMilliseconds)
        {
            int centiseconds = Mathf.FloorToInt((clamped * 100f) % 100f);
            return $"{minutes:00}:{seconds:00}:{centiseconds:00}";
        }

        return $"{minutes:00}:{seconds:00}";
    }

    public void ShowPopup(string message, float autoCloseSeconds = 0f)
    {
        ShowPopupInternal(message, autoCloseSeconds, null);
    }

    private void ShowPopupInternal(string message, float autoCloseSeconds, GameObject textToShowAfter)
    {
        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
            popupCoroutine = null;
        }

        isPopupActive = true;

        if (popupText != null) popupText.text = message;
        if (popupPanel != null) popupPanel.SetActive(true);

        if (autoCloseSeconds > 0f)
        {
            popupCoroutine = StartCoroutine(ClosePopupAfterDelay(autoCloseSeconds, textToShowAfter));
        }
    }

    public void ClosePopup()
    {
        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
            popupCoroutine = null;
        }

        isPopupActive = false;
        if (popupPanel != null) popupPanel.SetActive(false);
    }

    private IEnumerator ClosePopupAfterDelay(float delay, GameObject textToShowAfter)
    {
        yield return new WaitForSeconds(delay);
        popupCoroutine = null;
        ClosePopup();

        if (textToShowAfter != null)
        {
            textToShowAfter.SetActive(true);
        }
    }

    public void TogglePause()
    {
        if (!isGameActive) return;

        isPaused = !isPaused;
        if (isPaused)
        {
            AudioManager.Instance?.StopHackLoop();
        }
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        if (!isGameActive) return;

        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void ShowStep0_Move()
    {
        ShowPopup("Dùng [W][A][S][D] hoặc phím Mũi tên để di chuyển.");
    }

    public void TriggerStep1_Hide()
    {
        if (!enableTutorial || currentTutorialStep != 1) return;

        ShowPopupInternal("Nhấn [E] để chui vào thùng gỗ ẩn nấp!", 2.5f, null);
    }

    public void CompleteStep1_Hide()
    {
        if (!enableTutorial || currentTutorialStep != 1) return;

        ClosePopup();
        if (crateTextHide != null) crateTextHide.SetActive(true);
        currentTutorialStep = 2;
    }

    public void TriggerStep2_Dodge()
    {
        if (!enableTutorial || currentTutorialStep != 2) return;

        currentTutorialStep = 3;
        ShowPopupInternal("CẢNH BÁO: Né nón tầm nhìn màu vàng của lính gác!", 3f, floorTextDodge);
    }

    public void TriggerStep3_ExitHint()
    {
        if (!enableTutorial || currentTutorialStep != 3) return;

        currentTutorialStep = 4;
        if (exitTextGoal != null) exitTextGoal.SetActive(true);
        ShowPopupInternal("Tiến vào cửa sập để tẩu thoát!", 3f, null);
    }

    public void TriggerWin()
    {
        if (!isGameActive) return;
        isGameActive = false;
        isPaused = false;

        ClosePopup();
        if (pausePanel != null) pausePanel.SetActive(false);

        AudioManager.Instance?.StopHackLoop();
        AudioManager.Instance?.SetHiddenAudioState(false);
        AudioManager.Instance?.PlayWin();

        float clearTime = ElapsedTime;

        SaveLevelProgress(clearTime);
        LevelManager.Instance?.CompleteCurrentLevel(clearTime);

        int currentLevel = GetCurrentLevelNumber();
        float bestTime = PlayerPrefs.GetFloat($"BestTime_Level{currentLevel:D2}", clearTime);

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (winTimeText != null)
        {
            winTimeText.text = $"Thời gian: {FormatTime(clearTime, true)}";
        }

        if (winBestTimeText != null)
        {
            winBestTimeText.text = $"Kỷ lục: {FormatTime(bestTime, true)}";
        }

        Time.timeScale = 0f;
    }

    public void TriggerGameOver()
    {
        TriggerGameOver("Bạn đã bị phát hiện!");
    }

    public void TriggerGameOver(string reason)
    {
        if (!isGameActive) return;
        isGameActive = false;
        isPaused = false;

        ClosePopup();
        if (pausePanel != null) pausePanel.SetActive(false);

        AudioManager.Instance?.StopHackLoop();
        AudioManager.Instance?.SetHiddenAudioState(false);
        AudioManager.Instance?.PlayLose();

        if (loseReasonText != null)
        {
            loseReasonText.text = reason;
        }

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.NextLevel();
            return;
        }

        int nextLevel = GetCurrentLevelNumber() + 1;
        string nextSceneName = $"Level{nextLevel:D2}";

        if (nextLevel <= LevelManager.MaxPlayableLevels && Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            ReturnToMainMenu();
        }
    }

    public void ReturnToMainMenu(string mainMenuSceneName = "MainMenu")
    {
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogWarning($"[GameManager] Chưa tìm thấy Scene '{mainMenuSceneName}' trong Build Settings.");
        }
    }

    public void SaveLevelProgress(float clearTime)
    {
        int currentLevel = GetCurrentLevelNumber();

        int nextLevel = Mathf.Min(currentLevel + 1, LevelManager.MaxPlayableLevels);
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (nextLevel > unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", nextLevel);
        }

        if (clearTime > 0f)
        {
            string timeKey = $"BestTime_Level{currentLevel:D2}";
            float bestTime = PlayerPrefs.GetFloat(timeKey, float.MaxValue);
            if (clearTime < bestTime)
            {
                PlayerPrefs.SetFloat(timeKey, clearTime);
            }
        }

        PlayerPrefs.Save();
    }

    private int GetCurrentLevelNumber()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        string digits = Regex.Replace(sceneName, @"\D", "");
        return int.TryParse(digits, out int parsed) ? parsed : 1;
    }
}