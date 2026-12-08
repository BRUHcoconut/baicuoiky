using TMPro;
using UnityEngine;

public class MissionProfileUI : MonoBehaviour
{
    [Header("Text hiển thị thông số (3 dòng)")]
    public TextMeshProUGUI currentTargetText;
    public TextMeshProUGUI completedCountText;
    public TextMeshProUGUI totalRecordTimeText;

    [Header("Hoán đổi vị trí với bảng Cài đặt âm thanh")]
    public GameObject audioSettingsPanel;

    private void OnEnable()
    {
        RefreshProfileStats();
    }

    public void RefreshProfileStats()
    {
        int unlockedLevel = Mathf.Clamp(PlayerPrefs.GetInt("UnlockedLevel", 1), 1, 30);

        int clearedCount = 0;
        float totalBestTime = 0f;

        for (int i = 1; i <= 30; i++)
        {
            string key = $"BestTime_Level{i:D2}";
            if (PlayerPrefs.HasKey(key))
            {
                clearedCount++;
                totalBestTime += PlayerPrefs.GetFloat(key, 0f);
            }
        }

        if (currentTargetText != null)
        {
            currentTargetText.text = $"MỤC TIÊU HIỆN TẠI:  <color=#70F8DE>MÀN {unlockedLevel:D2}</color>";
        }

        if (completedCountText != null)
        {
            completedCountText.text = $"ĐÃ HOÀN THÀNH:  <color=#70F8DE>{clearedCount:D2} / 30</color>";
        }

        if (totalRecordTimeText != null)
        {
            if (clearedCount > 0)
            {
                int mins = Mathf.FloorToInt(totalBestTime / 60f);
                int secs = Mathf.FloorToInt(totalBestTime % 60f);
                int centisecs = Mathf.FloorToInt((totalBestTime * 100f) % 100f);
                totalRecordTimeText.text = $"TỔNG THỜI GIAN KỶ LỤC:  <color=#70F8DE>{mins:00}:{secs:00}:{centisecs:00}</color>";
            }
            else
            {
                totalRecordTimeText.text = "TỔNG THỜI GIAN KỶ LỤC:  <color=#64748B>--:--:--</color>";
            }
        }
    }

    public void ToggleAudioSettings()
    {
        if (audioSettingsPanel == null) return;

        bool openSettings = !audioSettingsPanel.activeSelf;
        audioSettingsPanel.SetActive(openSettings);
        gameObject.SetActive(!openSettings);
    }

    public void CloseAudioSettings()
    {
        if (audioSettingsPanel != null)
            audioSettingsPanel.SetActive(false);

        gameObject.SetActive(true);
    }
}