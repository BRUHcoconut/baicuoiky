using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MultiTriggerDoor : MonoBehaviour
{
    [Header("Điều kiện Mở khóa")]
    [Tooltip("Số lượng công tắc/máy chủ/mảnh dữ liệu cần hoàn thành để mở cửa.")]
    [Min(1)]
    public int requiredCount = 2;

    [Header("Collider & Hiển thị")]
    [Tooltip("Collider vật lý chặn đường khi chưa đủ điều kiện. Tự tìm nếu để trống.")]
    public Collider2D solidCollider;

    [Tooltip("Hình ảnh cánh cửa sẽ bị ẩn khi cửa mở.")]
    public GameObject doorVisual;

    [Tooltip("(Tùy chọn) GameObject cửa Exit sẽ được bật lên khi hoàn thành đủ mục tiêu.")]
    public GameObject exitTriggerToEnable;

    [Header("UI Tiến độ & Thông báo Tiếng Việt")]
    [Tooltip("Text hiển thị số mục tiêu đã hoàn thành (ví dụ: 1/2).")]
    public TextMeshProUGUI progressText;
    public string progressPrefix = "Mục tiêu: ";

    public string lockedMessageFormat = "Cửa đang khóa! Cần hoàn thành {0}/{1} mục tiêu.";
    public string unlockedMessage = "Hệ thống đã mở! Tiến vào cửa Exit để tẩu thoát.";

    [Min(0.5f)]
    public float popupDuration = 2.0f;

    [Min(0.5f)]
    public float messageCooldown = 2.5f;

    public UnityEvent onDoorUnlocked;

    private readonly HashSet<Object> completedSources = new HashSet<Object>();
    private int currentCount = 0;
    private bool isOpen = false;
    private float lastMessageTime = -999f;

    public int CurrentCount => currentCount;
    public bool IsOpen => isOpen;

    private void Awake()
    {
        if (solidCollider == null)
        {
            Collider2D[] colliders = GetComponents<Collider2D>();
            foreach (Collider2D col in colliders)
            {
                if (!col.isTrigger)
                {
                    solidCollider = col;
                    break;
                }
            }
        }

        if (exitTriggerToEnable != null)
        {
            exitTriggerToEnable.SetActive(false);
        }

        UpdateProgressUI();
    }

    public void RegisterCompletion(Object source)
    {
        if (isOpen) return;

        if (source != null)
        {
            if (!completedSources.Add(source)) return;
        }

        AddProgress(1);
    }

    public void AddProgress(int amount = 1)
    {
        if (isOpen || amount <= 0) return;

        currentCount = Mathf.Clamp(currentCount + amount, 0, requiredCount);
        UpdateProgressUI();

        if (currentCount >= requiredCount)
        {
            UnlockDoor();
        }
    }

    private void UpdateProgressUI()
    {
        if (progressText != null)
        {
            progressText.text = $"{progressPrefix}{currentCount}/{requiredCount}";
        }
    }

    private void UnlockDoor()
    {
        isOpen = true;
        AudioManager.Instance?.PlayDoorUnlock();

        if (solidCollider != null)
        {
            solidCollider.enabled = false;
        }

        if (doorVisual != null)
        {
            doorVisual.SetActive(false);
        }
        else
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.enabled = false;
            }
        }

        if (exitTriggerToEnable != null)
        {
            exitTriggerToEnable.SetActive(true);
        }

        if (GameManager.Instance != null && !string.IsNullOrEmpty(unlockedMessage))
        {
            GameManager.Instance.ShowPopup(unlockedMessage, popupDuration);
        }

        onDoorUnlocked?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        NotifyIfStillLocked(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        NotifyIfStillLocked(collision.collider);
    }

    private void NotifyIfStillLocked(Collider2D other)
    {
        if (isOpen || !other.CompareTag("Player")) return;

        if (Time.unscaledTime - lastMessageTime >= messageCooldown)
        {
            lastMessageTime = Time.unscaledTime;
            AudioManager.Instance?.PlayDoorLocked();

            if (GameManager.Instance != null && !string.IsNullOrEmpty(lockedMessageFormat))
            {
                string msg = string.Format(lockedMessageFormat, currentCount, requiredCount);
                GameManager.Instance.ShowPopup(msg, popupDuration);
            }
        }
    }
}
