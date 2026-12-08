using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject missionProfilePanel;
    public GameObject audioSettingsPanel;
    public GameObject levelSelectPanel;

    [Header("Cài đặt âm thanh (2 Slider)")]
    public Slider bgmSlider;
    public TextMeshProUGUI bgmPercentText;

    public Slider sfxSlider;
    public TextMeshProUGUI sfxPercentText;

    private const string KEY_BGM = "BGMVolume";
    private const string KEY_SFX = "SFXVolume";

    private void Start()
    {
        Time.timeScale = 1f;

        if (missionProfilePanel != null) missionProfilePanel.SetActive(true);
        if (audioSettingsPanel != null) audioSettingsPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);

        SetupSliders();
    }

    private void SetupSliders()
    {
        float fallbackBgm = PlayerPrefs.GetFloat(KEY_BGM, 0.7f);
        float fallbackSfx = PlayerPrefs.GetFloat(KEY_SFX, 0.8f);
        float savedBgm = AudioManager.Instance != null ? AudioManager.Instance.BGMVolume : fallbackBgm;
        float savedSfx = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : fallbackSfx;

        if (bgmSlider != null)
        {
            bgmSlider.minValue = 0f;
            bgmSlider.maxValue = 1f;
            bgmSlider.wholeNumbers = false;
            bgmSlider.value = savedBgm;
            bgmSlider.onValueChanged.AddListener(OnBgmChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;
            sfxSlider.wholeNumbers = false;
            sfxSlider.value = savedSfx;
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        }

        ApplyAudioValues(savedBgm, savedSfx);
    }

    public void OnBgmChanged(float value)
    {
        PlayerPrefs.SetFloat(KEY_BGM, value);
        PlayerPrefs.Save();
        ApplyAudioValues(value, sfxSlider != null ? sfxSlider.value : 0.8f);
    }

    public void OnSfxChanged(float value)
    {
        PlayerPrefs.SetFloat(KEY_SFX, value);
        PlayerPrefs.Save();
        ApplyAudioValues(bgmSlider != null ? bgmSlider.value : 0.7f, value);
    }

    private void ApplyAudioValues(float bgm, float sfx)
    {
        if (bgmPercentText != null)
            bgmPercentText.text = $"{Mathf.RoundToInt(bgm * 100f)}%";

        if (sfxPercentText != null)
            sfxPercentText.text = $"{Mathf.RoundToInt(sfx * 100f)}%";

        AudioManager.Instance?.SetBGMVolume(bgm);
        AudioManager.Instance?.SetSFXVolume(sfx);
    }

    public void OnClickPlay()
    {
        AudioManager.Instance?.PlayUIClick();
        int unlockedLevel = Mathf.Clamp(PlayerPrefs.GetInt("UnlockedLevel", 1), 1, 30);
        string sceneName = $"Level{unlockedLevel:D2}";

        if (Application.CanStreamedLevelBeLoaded(sceneName))
            SceneManager.LoadScene(sceneName);
        else
            SceneManager.LoadScene("Level01");
    }

    public void OnClickOpenLevelSelect()
    {
        AudioManager.Instance?.PlayUIClick();
        if (audioSettingsPanel != null) audioSettingsPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    public void OnClickCloseLevelSelect()
    {
        AudioManager.Instance?.PlayUIClick();
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
    }

    public void OnClickToggleSettings()
    {
        AudioManager.Instance?.PlayUIClick();
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (audioSettingsPanel == null) return;

        bool isOpening = !audioSettingsPanel.activeSelf;
        audioSettingsPanel.SetActive(isOpening);

        if (missionProfilePanel != null)
            missionProfilePanel.SetActive(!isOpening);
    }

    public void OnClickCloseSettings()
    {
        AudioManager.Instance?.PlayUIClick();
        if (audioSettingsPanel != null) audioSettingsPanel.SetActive(false);
        if (missionProfilePanel != null) missionProfilePanel.SetActive(true);
    }

    public void OnClickQuit()
    {
        AudioManager.Instance?.PlayUIClick();
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}