using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [Header("Cấu hình Khóa theo Màu")]
    [Tooltip("Màu thẻ yêu cầu để mở cửa này.")]
    public KeyColor requiredKeyColor = KeyColor.Red;

    [Tooltip("Tiêu hao thẻ sau khi mở cửa.")]
    public bool consumeKeycardOnOpen = false;

    [Header("Collider & Hiển thị")]
    [Tooltip("Collider vật lý (không tick Is Trigger) chặn đường đi. Tự tìm nếu để trống.")]
    public Collider2D solidCollider;

    [Tooltip("Object hình ảnh cánh cửa (ẩn đi khi mở). Để trống sẽ tắt SpriteRenderer.")]
    public GameObject doorVisual;

    [Header("Thông báo Tiếng Việt (Để trống sẽ tự sinh theo màu thẻ)")]
    public string customLockedMessage = "";
    public string customUnlockedMessage = "";

    [Min(0.5f)]
    public float popupDuration = 2.0f;

    [Tooltip("Thời gian chờ giữa 2 lần hiện thông báo khi chưa có thẻ.")]
    [Min(0.5f)]
    public float messageCooldown = 2.5f;

    private bool isOpen = false;
    private float lastMessageTime = -999f;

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
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryUnlock(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryUnlock(collision.collider);
    }

    private void TryUnlock(Collider2D other)
    {
        if (isOpen || !other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }
        if (player == null) return;

        if (player.HasKeycard(requiredKeyColor))
        {
            if (consumeKeycardOnOpen)
            {
                player.ConsumeKeycard(requiredKeyColor);
            }
            OpenDoor();
        }
        else if (Time.unscaledTime - lastMessageTime >= messageCooldown)
        {
            lastMessageTime = Time.unscaledTime;
            AudioManager.Instance?.PlayDoorLocked();

            if (GameManager.Instance != null)
            {
                string cardName = KeycardItem.GetDefaultVietnameseName(requiredKeyColor);
                string msg = string.IsNullOrEmpty(customLockedMessage)
                    ? $"Cửa đang khóa! Cần tìm {cardName} để mở."
                    : customLockedMessage;

                GameManager.Instance.ShowPopup(msg, popupDuration);
            }
        }
    }

    private void OpenDoor()
    {
        isOpen = true;
        AudioManager.Instance?.PlayDoorUnlock();

        if (solidCollider != null)
        {
            solidCollider.enabled = false;
        }

        if (GameManager.Instance != null)
        {
            string cardName = KeycardItem.GetDefaultVietnameseName(requiredKeyColor);
            string msg = string.IsNullOrEmpty(customUnlockedMessage)
                ? $"Đã mở khóa cửa bằng {cardName}!"
                : customUnlockedMessage;

            GameManager.Instance.ShowPopup(msg, popupDuration);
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
    }
}
