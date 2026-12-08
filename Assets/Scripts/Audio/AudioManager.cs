using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string BgmPrefKey = "DotNhap_BGMVolume";
    private const string SfxPrefKey = "DotNhap_SFXVolume";
    private const string LegacyBgmPrefKey = "BGMVolume";
    private const string LegacySfxPrefKey = "SFXVolume";
    private const string MutePrefKey = "DotNhap_IsMuted";

    [Header("Audio Mixer & Parameters")]
    public AudioMixer audioMixer;
    public string bgmVolumeParam = "BGMVolume";
    public string sfxVolumeParam = "SFXVolume";

    [Tooltip("(Tùy chọn) Tên parameter Low-pass Cutoff trên AudioMixer (để trống nếu dùng AudioLowPassFilter).")]
    public string lowpassCutoffParam = "";

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Nhạc nền (BGM - Loop)")]
    [Tooltip("Nhạc nền tại Scene MainMenu.")]
    public AudioClip bgmMenuClip;

    [Tooltip("Nhạc nền khi vào các màn chơi Level01 - Level30.")]
    public AudioClip bgmStealthClip;

    [Tooltip("Nhạc nền dự phòng nếu chưa gán bgmMenuClip / bgmStealthClip.")]
    public AudioClip defaultBgmClip;

    [Tooltip("Tự động chuyển mượt nhạc nền khi đổi Scene giữa MainMenu và Level.")]
    public bool autoSwitchBgmOnSceneLoad = true;

    [Min(0f)]
    public float bgmFadeDuration = 0.45f;

    [Range(0f, 1f)]
    public float defaultBgmVolume = 0.8f;

    [Range(0f, 1f)]
    public float defaultSfxVolume = 0.9f;

    [Header("Hiệu ứng Low-pass khi Ẩn nấp")]
    [Tooltip("Tần số cắt bình thường (Hz).")]
    public float normalCutoffFrequency = 22000f;

    [Tooltip("Tần số cắt khi Player đang ẩn nấp (bóp nghẹt âm trầm).")]
    public float hiddenCutoffFrequency = 550f;

    [Min(1f)]
    public float lowpassTransitionSpeed = 12f;

    [Header("Kho SFX Gameplay (10 vai trò chính & mở rộng)")]
    public AudioClip uiClickClip;
    public AudioClip winClip;
    public AudioClip loseClip;
    public AudioClip keycardPickupClip;
    public AudioClip doorLockedClip;
    public AudioClip doorUnlockClip;
    public AudioClip hideClip;
    public AudioClip hideEnterClip;
    public AudioClip hideExitClip;
    public AudioClip hackLoopClip;
    public AudioClip terminalHackClip;
    public AudioClip distractClip;
    public AudioClip alertClip;
    public AudioClip suspiciousClip;
    public AudioClip takedownClip;
    public AudioClip[] footstepClips;

    private AudioSource hackLoopSource;
    private AudioLowPassFilter bgmLowPassFilter;
    private Coroutine bgmFadeCoroutine;

    private float bgmVolume = 0.8f;
    private float sfxVolume = 0.9f;
    private float bgmFadeFactor = 1f;
    private bool isMuted = false;
    private float targetCutoffFrequency;
    private float currentCutoffFrequency;

    public float BGMVolume => bgmVolume;
    public float SFXVolume => sfxVolume;
    public bool IsMuted => isMuted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureAudioSources();
        LoadVolumeSettings();

        currentCutoffFrequency = normalCutoffFrequency;
        targetCutoffFrequency = normalCutoffFrequency;
        ApplyLowpassCutoff(currentCutoffFrequency);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        ApplyAllMixerVolumes();

        AudioClip initialBgm = ResolveBgmForScene(SceneManager.GetActiveScene().name);
        if (initialBgm != null)
        {
            PlayBGM(initialBgm, true);
        }
    }

    private void Update()
    {
        if (Mathf.Abs(currentCutoffFrequency - targetCutoffFrequency) > 1f)
        {
            currentCutoffFrequency = Mathf.Lerp(
                currentCutoffFrequency,
                targetCutoffFrequency,
                Time.unscaledDeltaTime * lowpassTransitionSpeed
            );
            ApplyLowpassCutoff(currentCutoffFrequency);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopHackLoop();
        SetHiddenAudioState(false);

        if (!autoSwitchBgmOnSceneLoad) return;

        AudioClip nextBgm = ResolveBgmForScene(scene.name);
        if (nextBgm != null)
        {
            PlayBGMSmooth(nextBgm, true, bgmFadeDuration);
        }
    }

    private AudioClip ResolveBgmForScene(string sceneName)
    {
        if (string.Equals(sceneName, "MainMenu", StringComparison.OrdinalIgnoreCase))
        {
            return bgmMenuClip != null ? bgmMenuClip : defaultBgmClip;
        }

        if (!string.IsNullOrEmpty(sceneName) && sceneName.StartsWith("Level", StringComparison.OrdinalIgnoreCase))
        {
            return bgmStealthClip != null ? bgmStealthClip : defaultBgmClip;
        }

        return defaultBgmClip != null ? defaultBgmClip : (bgmStealthClip != null ? bgmStealthClip : bgmMenuClip);
    }

    private void EnsureAudioSources()
    {
        if (bgmSource == null)
        {
            GameObject bgmObj = new GameObject("BGM_Source");
            bgmObj.transform.SetParent(transform);
            bgmSource = bgmObj.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFX_Source");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }

        if (hackLoopSource == null)
        {
            GameObject hackObj = new GameObject("SFX_HackLoop_Source");
            hackObj.transform.SetParent(transform);
            hackLoopSource = hackObj.AddComponent<AudioSource>();
            hackLoopSource.loop = true;
            hackLoopSource.playOnAwake = false;
            hackLoopSource.outputAudioMixerGroup = sfxSource.outputAudioMixerGroup;
        }

        bgmLowPassFilter = bgmSource.GetComponent<AudioLowPassFilter>();
        if (bgmLowPassFilter == null)
        {
            bgmLowPassFilter = bgmSource.gameObject.AddComponent<AudioLowPassFilter>();
        }
        bgmLowPassFilter.cutoffFrequency = normalCutoffFrequency;
    }

    private void LoadVolumeSettings()
    {
        bgmVolume = PlayerPrefs.HasKey(BgmPrefKey)
            ? PlayerPrefs.GetFloat(BgmPrefKey, defaultBgmVolume)
            : PlayerPrefs.GetFloat(LegacyBgmPrefKey, defaultBgmVolume);

        sfxVolume = PlayerPrefs.HasKey(SfxPrefKey)
            ? PlayerPrefs.GetFloat(SfxPrefKey, defaultSfxVolume)
            : PlayerPrefs.GetFloat(LegacySfxPrefKey, defaultSfxVolume);

        isMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
    }

    public void SetBGMVolume(float linearVolume)
    {
        bgmVolume = Mathf.Clamp01(linearVolume);
        PlayerPrefs.SetFloat(BgmPrefKey, bgmVolume);
        PlayerPrefs.SetFloat(LegacyBgmPrefKey, bgmVolume);
        PlayerPrefs.Save();
        ApplyAllMixerVolumes();
    }

    public void SetSFXVolume(float linearVolume)
    {
        sfxVolume = Mathf.Clamp01(linearVolume);
        PlayerPrefs.SetFloat(SfxPrefKey, sfxVolume);
        PlayerPrefs.SetFloat(LegacySfxPrefKey, sfxVolume);
        PlayerPrefs.Save();
        ApplyAllMixerVolumes();
    }

    public void ToggleMute()
    {
        SetMuted(!isMuted);
    }

    public void SetMuted(bool muted)
    {
        isMuted = muted;
        PlayerPrefs.SetInt(MutePrefKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAllMixerVolumes();
    }

    private void ApplyAllMixerVolumes()
    {
        float effectiveBgm = isMuted ? 0f : bgmVolume;
        float effectiveSfx = isMuted ? 0f : sfxVolume;

        if (audioMixer != null)
        {
            if (!string.IsNullOrEmpty(bgmVolumeParam))
            {
                audioMixer.SetFloat(bgmVolumeParam, LinearToDecibels(effectiveBgm));
            }
            if (!string.IsNullOrEmpty(sfxVolumeParam))
            {
                audioMixer.SetFloat(sfxVolumeParam, LinearToDecibels(effectiveSfx));
            }
        }

        if (bgmSource != null)
        {
            bgmSource.volume = bgmSource.outputAudioMixerGroup == null
                ? effectiveBgm * bgmFadeFactor
                : bgmFadeFactor;
        }

        if (sfxSource != null && sfxSource.outputAudioMixerGroup == null)
        {
            sfxSource.volume = effectiveSfx;
        }

        if (hackLoopSource != null)
        {
            hackLoopSource.outputAudioMixerGroup = sfxSource != null ? sfxSource.outputAudioMixerGroup : null;
            hackLoopSource.volume = hackLoopSource.outputAudioMixerGroup == null
                ? effectiveSfx
                : (isMuted ? 0f : 1f);
        }
    }

    private static float LinearToDecibels(float linear)
    {
        if (linear <= 0.0001f) return -80f;
        return Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f;
    }

    public void SetHiddenAudioState(bool isHidden)
    {
        targetCutoffFrequency = isHidden ? hiddenCutoffFrequency : normalCutoffFrequency;
    }

    private void ApplyLowpassCutoff(float cutoff)
    {
        if (bgmLowPassFilter != null)
        {
            bgmLowPassFilter.cutoffFrequency = cutoff;
        }

        if (audioMixer != null && !string.IsNullOrEmpty(lowpassCutoffParam))
        {
            audioMixer.SetFloat(lowpassCutoffParam, cutoff);
        }
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (bgmSource == null || clip == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmFadeFactor = 1f;
        ApplyAllMixerVolumes();
        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    public void PlayBGMSmooth(AudioClip nextClip, bool loop = true, float fadeDuration = 0.45f)
    {
        if (bgmSource == null || nextClip == null) return;
        if (bgmSource.clip == nextClip && bgmSource.isPlaying) return;

        if (!bgmSource.isPlaying || fadeDuration <= 0.01f)
        {
            PlayBGM(nextClip, loop);
            return;
        }

        if (bgmFadeCoroutine != null)
        {
            StopCoroutine(bgmFadeCoroutine);
        }
        bgmFadeCoroutine = StartCoroutine(FadeSwitchBgmRoutine(nextClip, loop, fadeDuration));
    }

    private IEnumerator FadeSwitchBgmRoutine(AudioClip nextClip, bool loop, float duration)
    {
        float half = duration * 0.5f;
        float t = 0f;

        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            bgmFadeFactor = 1f - Mathf.Clamp01(t / half);
            ApplyAllMixerVolumes();
            yield return null;
        }

        bgmSource.clip = nextClip;
        bgmSource.loop = loop;
        bgmSource.Play();

        t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            bgmFadeFactor = Mathf.Clamp01(t / half);
            ApplyAllMixerVolumes();
            yield return null;
        }

        bgmFadeFactor = 1f;
        ApplyAllMixerVolumes();
        bgmFadeCoroutine = null;
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {
        if (sfxSource == null || clip == null || isMuted) return;

        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        sfxSource.pitch = 1f;
    }

    public void StartHackLoop()
    {
        if (hackLoopSource == null) return;

        AudioClip clipToPlay = hackLoopClip != null ? hackLoopClip : terminalHackClip;
        if (clipToPlay == null) return;

        if (hackLoopSource.isPlaying && hackLoopSource.clip == clipToPlay) return;

        hackLoopSource.clip = clipToPlay;
        hackLoopSource.loop = true;
        ApplyAllMixerVolumes();
        hackLoopSource.Play();
    }

    public void StopHackLoop()
    {
        if (hackLoopSource != null && hackLoopSource.isPlaying)
        {
            hackLoopSource.Stop();
        }
    }

    public void PlayFootstep()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;
        AudioClip clip = footstepClips[UnityEngine.Random.Range(0, footstepClips.Length)];
        PlaySFX(clip, 0.7f, UnityEngine.Random.Range(0.94f, 1.06f));
    }

    public void PlayHide()
    {
        AudioClip clip = hideClip != null ? hideClip : (hideEnterClip != null ? hideEnterClip : hideExitClip);
        PlaySFX(clip);
    }

    public void PlayHideToggle(bool enteringHide)
    {
        AudioClip clip = enteringHide
            ? (hideEnterClip != null ? hideEnterClip : hideClip)
            : (hideExitClip != null ? hideExitClip : hideClip);
        PlaySFX(clip);
    }

    public void PlaySuspicious()
    {
        PlaySFX(suspiciousClip);
    }

    public void PlayAlert()
    {
        PlaySFX(alertClip);
    }

    public void PlayTerminalHack()
    {
        PlaySFX(terminalHackClip != null ? terminalHackClip : hackLoopClip);
    }

    public void PlayDistract()
    {
        PlaySFX(distractClip != null ? distractClip : terminalHackClip);
    }

    public void PlayTakedown()
    {
        PlaySFX(takedownClip);
    }

    public void PlayKeycardPickup()
    {
        PlaySFX(keycardPickupClip);
    }

    public void PlayDoorUnlock()
    {
        PlaySFX(doorUnlockClip);
    }

    public void PlayDoorLocked()
    {
        PlaySFX(doorLockedClip);
    }

    public void PlayWin()
    {
        PlaySFX(winClip);
    }

    public void PlayLose()
    {
        PlaySFX(loseClip);
    }

    public void PlayUIClick()
    {
        PlaySFX(uiClickClip);
    }
}
