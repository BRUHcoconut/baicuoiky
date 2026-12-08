using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Tham chiếu Nhân vật")]
    public PlayerController player;

    [Header("HUD Trạng thái")]
    [Tooltip("Badge hiển thị chữ 'ĐANG ẨN NẤP' khi Player ẩn nấp.")]
    public GameObject hiddenBadge;
    public GameObject keycardBadge;
    public TextMeshProUGUI keycardBadgeText;
    public TextMeshProUGUI hiddenBadgeText;

    [Tooltip("Hiển thị tên màn hiện tại (ví dụ: L01 - Huấn luyện).")]
    public TextMeshProUGUI levelNameText;

    [HideInInspector]
    public string trackedKeycardId = "Red";

    [Header("Tiêu đề các Panel Tiếng Việt")]
    public TextMeshProUGUI pauseTitleText;
    public TextMeshProUGUI winTitleText;
    public TextMeshProUGUI loseTitleText;

    [Header("Âm lượng trong Menu Tạm dừng (Tùy chọn)")]
    public Slider pauseBgmSlider;
    public Slider pauseSfxSlider;
    public TextMeshProUGUI muteButtonText;

    private static readonly KeyColor[] AllKeyColors = (KeyColor[])System.Enum.GetValues(typeof(KeyColor));

    private bool lastHiddenState = false;
    private int lastKeycardMask = -1;
    private bool isSyncingSliders = false;

    private void Awake()
    {
        if (keycardBadge != null && keycardBadgeText == null)
        {
            keycardBadgeText = keycardBadge.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (hiddenBadge != null && hiddenBadgeText == null)
        {
            hiddenBadgeText = hiddenBadge.GetComponentInChildren<TextMeshProUGUI>(true);
        }
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.GetComponent<PlayerController>();
            }
        }

        ApplyVietnameseLabels();
        UpdateLevelTitle();
        BindPauseAudioSliders();
        SyncPauseAudioUI();

        if (hiddenBadge != null)
        {
            if (hiddenBadgeText != null) hiddenBadgeText.text = "ĐANG ẨN NẤP";
            hiddenBadge.SetActive(false);
        }

        if (keycardBadge != null)
        {
            keycardBadge.SetActive(false);
        }
    }

    private void Update()
    {
        if (player == null) return;

        if (player.isHidden != lastHiddenState)
        {
            lastHiddenState = player.isHidden;
            if (hiddenBadge != null)
            {
                hiddenBadge.SetActive(lastHiddenState);
            }
        }

        if (keycardBadge != null)
        {
            int currentMask = 0;
            for (int i = 0; i < AllKeyColors.Length; i++)
            {
                if (player.HasKeycard(AllKeyColors[i]))
                {
                    currentMask |= (1 << i);
                }
            }

            if (currentMask != lastKeycardMask)
            {
                lastKeycardMask = currentMask;
                RefreshKeycardBadgeUI();
            }
        }
    }

    private void RefreshKeycardBadgeUI()
    {
        List<KeyColor> heldColors = new List<KeyColor>();
        for (int i = 0; i < AllKeyColors.Length; i++)
        {
            if (player.HasKeycard(AllKeyColors[i]))
            {
                heldColors.Add(AllKeyColors[i]);
            }
        }

        bool hasCard = heldColors.Count > 0;
        keycardBadge.SetActive(hasCard);

        if (!hasCard || keycardBadgeText == null) return;

        if (heldColors.Count == 1)
        {
            KeyColor singleColor = heldColors[0];
            keycardBadgeText.text = KeycardItem.GetDefaultVietnameseName(singleColor).ToUpper();
            keycardBadgeText.color = GetKeycardUIColor(singleColor);
        }
        else
        {
            keycardBadgeText.color = Color.white;
            List<string> parts = new List<string>(heldColors.Count);
            for (int i = 0; i < heldColors.Count; i++)
            {
                KeyColor c = heldColors[i];
                string hex = ColorUtility.ToHtmlStringRGB(GetKeycardUIColor(c));
                string label = KeycardItem.GetDefaultVietnameseName(c).ToUpper();
                parts.Add($"<color=#{hex}>{label}</color>");
            }
            keycardBadgeText.text = string.Join(" · ", parts);
        }
    }

    private static Color32 GetKeycardUIColor(KeyColor color)
    {
        return color switch
        {
            KeyColor.Red => new Color32(255, 75, 75, 255),
            KeyColor.Blue => new Color32(75, 180, 255, 255),
            KeyColor.Gold => new Color32(255, 215, 0, 255),
            KeyColor.Master => new Color32(210, 120, 255, 255),
            _ => new Color32(255, 255, 255, 255)
        };
    }

    private void ApplyVietnameseLabels()
    {
        if (pauseTitleText != null) pauseTitleText.text = "TẠM DỪNG";
        if (winTitleText != null) winTitleText.text = "HOÀN THÀNH NHIỆM VỤ";
        if (loseTitleText != null) loseTitleText.text = "THẤT BẠI";
    }

    private void UpdateLevelTitle()
    {
        if (levelNameText == null || LevelManager.Instance == null) return;

        LevelManager.LevelData data = LevelManager.Instance.GetLevelData(LevelManager.Instance.CurrentLevelIndex);
        if (data != null && !string.IsNullOrEmpty(data.levelName))
        {
            levelNameText.text = data.levelName;
        }
    }

    private void BindPauseAudioSliders()
    {
        if (pauseBgmSlider != null)
        {
            pauseBgmSlider.minValue = 0f;
            pauseBgmSlider.maxValue = 1f;
            pauseBgmSlider.onValueChanged.RemoveListener(OnPauseBGMChanged);
            pauseBgmSlider.onValueChanged.AddListener(OnPauseBGMChanged);
        }

        if (pauseSfxSlider != null)
        {
            pauseSfxSlider.minValue = 0f;
            pauseSfxSlider.maxValue = 1f;
            pauseSfxSlider.onValueChanged.RemoveListener(OnPauseSFXChanged);
            pauseSfxSlider.onValueChanged.AddListener(OnPauseSFXChanged);
        }
    }

    public void SyncPauseAudioUI()
    {
        if (AudioManager.Instance == null) return;

        isSyncingSliders = true;
        if (pauseBgmSlider != null) pauseBgmSlider.value = AudioManager.Instance.BGMVolume;
        if (pauseSfxSlider != null) pauseSfxSlider.value = AudioManager.Instance.SFXVolume;
        isSyncingSliders = false;

        if (muteButtonText != null)
        {
            muteButtonText.text = AudioManager.Instance.IsMuted ? "ÂM THANH: TẮT" : "ÂM THANH: BẬT";
        }
    }

    public void OnClickPause()
    {
        AudioManager.Instance?.PlayUIClick();
        GameManager.Instance?.TogglePause();
        SyncPauseAudioUI();
    }

    public void OnClickResume()
    {
        AudioManager.Instance?.PlayUIClick();
        GameManager.Instance?.ResumeGame();
    }

    public void OnClickRestart()
    {
        AudioManager.Instance?.PlayUIClick();
        GameManager.Instance?.RestartGame();
    }

    public void OnClickNextLevel()
    {
        AudioManager.Instance?.PlayUIClick();
        GameManager.Instance?.NextLevel();
    }

    public void OnClickMainMenu()
    {
        AudioManager.Instance?.PlayUIClick();
        string menuScene = LevelManager.Instance != null ? LevelManager.Instance.mainMenuSceneName : "MainMenu";
        GameManager.Instance?.ReturnToMainMenu(menuScene);
    }

    public void OnPauseBGMChanged(float value)
    {
        if (isSyncingSliders || AudioManager.Instance == null) return;
        AudioManager.Instance.SetBGMVolume(value);
    }

    public void OnPauseSFXChanged(float value)
    {
        if (isSyncingSliders || AudioManager.Instance == null) return;
        AudioManager.Instance.SetSFXVolume(value);
    }

    public void OnClickToggleMute()
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.ToggleMute();
        AudioManager.Instance.PlayUIClick();
        SyncPauseAudioUI();
    }
}