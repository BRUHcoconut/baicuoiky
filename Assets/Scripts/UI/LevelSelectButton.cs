using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public class LevelSelectButton : MonoBehaviour
{
    [Tooltip("Để 0 để tự động lấy số màn theo thứ tự xếp trong LevelGrid (1 -> 30).")]
    public int levelNumber = 0;

    [Header("3 dòng chữ bên trong ô")]
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI numberText;
    public TextMeshProUGUI subText;

    private Button button;
    private Image bgImage;
    private Outline borderOutline;

    private readonly Color completedBg = new Color32(13, 22, 34, 255);
    private readonly Color completedBorder = new Color32(35, 53, 73, 255);
    private readonly Color cyanAccent = new Color32(112, 248, 222, 255);
    private readonly Color whiteText = new Color32(229, 238, 243, 255);

    private readonly Color currentBg = new Color32(22, 24, 29, 255);
    private readonly Color amberAccent = new Color32(245, 158, 11, 255);

    private readonly Color lockedBg = new Color32(9, 16, 25, 255);
    private readonly Color lockedBorder = new Color32(22, 34, 49, 255);
    private readonly Color lockedText = new Color32(59, 76, 99, 255);

    private void Awake()
    {
        button = GetComponent<Button>();
        bgImage = GetComponent<Image>();
        borderOutline = GetComponent<Outline>();

        if (levelNumber <= 0)
        {
            levelNumber = transform.GetSiblingIndex() + 1;
        }

        button.onClick.AddListener(OnClickLevel);
    }

    private void OnEnable()
    {
        RefreshCardState();
    }

    public void RefreshCardState()
    {
        int unlockedLevel = Mathf.Clamp(PlayerPrefs.GetInt("UnlockedLevel", 1), 1, 30);
        string timeKey = $"BestTime_Level{levelNumber:D2}";
        float bestTime = PlayerPrefs.GetFloat(timeKey, -1f);

        if (numberText != null)
            numberText.text = $"{levelNumber:D2}";

        if (bestTime > 0f)
        {
            button.interactable = true;
            SetCardStyle(completedBg, completedBorder, cyanAccent, whiteText, cyanAccent);

            int mins = Mathf.FloorToInt(bestTime / 60f);
            int secs = Mathf.FloorToInt(bestTime % 60f);
            if (statusText != null) statusText.text = "HOÀN THÀNH";
            if (subText != null) subText.text = $"KỶ LỤC {mins:00}:{secs:00}";
        }
        else if (levelNumber <= unlockedLevel)
        {
            button.interactable = true;
            SetCardStyle(currentBg, amberAccent, amberAccent, amberAccent, amberAccent);

            if (statusText != null) statusText.text = "HIỆN TẠI";
            if (subText != null) subText.text = "SẴN SÀNG";
        }
        else
        {
            button.interactable = false;
            SetCardStyle(lockedBg, lockedBorder, lockedText, lockedText, lockedText);

            if (statusText != null) statusText.text = "KHÓA";
            if (subText != null) subText.text = "CHƯA MỞ";
        }
    }

    private void SetCardStyle(Color bg, Color border, Color statusCol, Color numCol, Color subCol)
    {
        if (bgImage != null) bgImage.color = bg;
        if (borderOutline != null) borderOutline.effectColor = border;
        if (statusText != null) statusText.color = statusCol;
        if (numberText != null) numberText.color = numCol;
        if (subText != null) subText.color = subCol;
    }

    private void OnClickLevel()
    {
        AudioManager.Instance?.PlayUIClick();
        string sceneName = $"Level{levelNumber:D2}";
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning($"[LevelSelect] Chưa có Scene '{sceneName}' trong Build Settings.");
        }
    }
}