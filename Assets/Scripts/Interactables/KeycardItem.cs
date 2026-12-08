using UnityEngine;

public enum KeyColor
{
    Red,
    Blue,
    Gold,
    Master
}

public class KeycardItem : MonoBehaviour
{
    [Header("Thông tin Thẻ từ")]
    public KeyColor keyColor = KeyColor.Red;

    [Tooltip("Tên hiển thị tùy chỉnh. Để trống sẽ tự lấy tên tiếng Việt theo Key Color.")]
    public string customDisplayName = "";

    [Header("Liên kết Cửa đa mục tiêu (Tùy chọn cho L17, L19)")]
    [Tooltip("Gán nếu vật phẩm này dùng để đếm số lượng mở MultiTriggerDoor.")]
    public MultiTriggerDoor linkedMultiDoor;

    [Header("Thông báo khi nhặt")]
    public bool showPickupPopup = true;

    [Min(0.5f)]
    public float pickupPopupDuration = 1.8f;

    private bool isCollected = false;

    public static string GetDefaultVietnameseName(KeyColor color)
    {
        switch (color)
        {
            case KeyColor.Red: return "Thẻ từ Đỏ";
            case KeyColor.Blue: return "Thẻ từ Xanh";
            case KeyColor.Gold: return "Thẻ từ Vàng";
            case KeyColor.Master: return "Thẻ từ Master";
            default: return "Thẻ từ";
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || !other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }
        if (player == null) return;

        isCollected = true;
        player.CollectKeycard(keyColor);
        AudioManager.Instance?.PlayKeycardPickup();

        if (linkedMultiDoor != null)
        {
            linkedMultiDoor.RegisterCompletion(this);
        }

        if (showPickupPopup && GameManager.Instance != null)
        {
            string displayName = string.IsNullOrEmpty(customDisplayName)
                ? GetDefaultVietnameseName(keyColor)
                : customDisplayName;

            GameManager.Instance.ShowPopup(
                $"Đã nhặt {displayName}!",
                pickupPopupDuration
            );
        }

        gameObject.SetActive(false);
    }
}
