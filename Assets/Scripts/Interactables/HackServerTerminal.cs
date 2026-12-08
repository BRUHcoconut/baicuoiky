using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HackServerTerminal : MonoBehaviour
{
    [Header("Thời gian Hack")]
    [Tooltip("Thời gian giữ phím [E] để hoàn thành hack (giây).")]
    [Min(0.2f)]
    public float hackDuration = 2.0f;

    [Tooltip("Reset tiến trình hack về 0 nếu nhả phím [E] giữa chừng.")]
    public bool resetOnRelease = true;

    [Header("Liên kết Cửa mở khóa")]
    [Tooltip("Danh sách MultiTriggerDoor sẽ nhận tiến độ khi máy chủ này được hack xong.")]
    public MultiTriggerDoor[] targetDoors;

    [Header("Liên kết Lưới Laser")]
    [Tooltip("Danh sách LaserBeam sẽ bị ngắt vĩnh viễn khi máy chủ này được hack xong.")]
    public LaserBeam[] targetLasers;

    [Header("UI & Trực quan")]
    [Tooltip("GameObject hiển thị icon [E] khi Player lại gần.")]
    public GameObject interactPrompt;

    [Tooltip("Root của thanh tiến trình hack (hiện lên khi đang giữ [E]).")]
    public GameObject progressBarRoot;

    [Tooltip("Image dạng Filled (Fill Amount 0 -> 1) hiển thị tiến trình hack.")]
    public Image progressFillImage;

    [Tooltip("Slider (tùy chọn thay cho Image) hiển thị tiến trình hack.")]
    public Slider progressSlider;

    [Tooltip("(Tùy chọn) Đổi màu sprite thiết bị sau khi hack xong.")]
    public SpriteRenderer terminalSprite;
    public Color hackedColor = new Color(0.2f, 1f, 0.5f, 1f);

    [Header("Thông báo & Sự kiện")]
    public string hackedMessage = "Đã hack xong thiết bị!";
    public bool showPopupOnComplete = true;

    [Min(0.5f)]
    public float popupDuration = 1.6f;

    public UnityEvent onHackCompleted;

    private float currentProgress = 0f;
    private bool isHacked = false;
    private bool playerInRange = false;
    private bool isHackAudioPlaying = false;

    public bool IsHacked => isHacked;
    public float ProgressNormalized => hackDuration > 0f ? Mathf.Clamp01(currentProgress / hackDuration) : 1f;

    private void Awake()
    {
        if (terminalSprite == null)
        {
            terminalSprite = GetComponent<SpriteRenderer>();
        }

        SetPromptVisible(false);
        UpdateProgressUI(false);
    }

    public void SetPromptVisible(bool visible)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(visible && !isHacked);
        }
    }

    public void TickHack(float deltaTime)
    {
        if (isHacked || !playerInRange) return;

        if (!isHackAudioPlaying)
        {
            isHackAudioPlaying = true;
            AudioManager.Instance?.StartHackLoop();
        }

        currentProgress += deltaTime;
        UpdateProgressUI(true);

        if (currentProgress >= hackDuration)
        {
            CompleteHack();
        }
    }

    public void ResetHackProgress()
    {
        if (isHackAudioPlaying)
        {
            isHackAudioPlaying = false;
            AudioManager.Instance?.StopHackLoop();
        }

        if (isHacked) return;

        if (resetOnRelease && currentProgress > 0f)
        {
            currentProgress = 0f;
            UpdateProgressUI(false);
        }
    }

    private void CompleteHack()
    {
        isHacked = true;
        currentProgress = hackDuration;

        if (isHackAudioPlaying)
        {
            isHackAudioPlaying = false;
            AudioManager.Instance?.StopHackLoop();
        }

        SetPromptVisible(false);
        UpdateProgressUI(false);

        if (terminalSprite != null)
        {
            terminalSprite.color = hackedColor;
        }

        if (targetDoors != null)
        {
            foreach (MultiTriggerDoor door in targetDoors)
            {
                if (door != null)
                {
                    door.RegisterCompletion(this);
                }
            }
        }

        if (targetLasers != null)
        {
            foreach (LaserBeam laser in targetLasers)
            {
                if (laser != null)
                {
                    laser.DisablePermanently();
                }
            }
        }

        if (showPopupOnComplete && GameManager.Instance != null && !string.IsNullOrEmpty(hackedMessage))
        {
            GameManager.Instance.ShowPopup(hackedMessage, popupDuration);
        }

        onHackCompleted?.Invoke();
    }

    private void UpdateProgressUI(bool active)
    {
        if (progressBarRoot != null && progressBarRoot.activeSelf != active)
        {
            progressBarRoot.SetActive(active);
        }

        float ratio = ProgressNormalized;
        if (progressFillImage != null)
        {
            progressFillImage.fillAmount = ratio;
        }

        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.value = ratio;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isHacked || !other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }
        if (player == null) return;

        playerInRange = true;
        player.SetCurrentHackTerminal(this);
        SetPromptVisible(!player.isHidden);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }

        playerInRange = false;
        SetPromptVisible(false);
        ResetHackProgress();

        if (player != null)
        {
            player.ClearCurrentHackTerminal(this);
        }
    }

    private void OnDisable()
    {
        if (isHackAudioPlaying)
        {
            isHackAudioPlaying = false;
            AudioManager.Instance?.StopHackLoop();
        }
    }
}