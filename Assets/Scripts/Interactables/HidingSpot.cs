using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    [Header("Prompt UI")]
    [Tooltip("GameObject hiển thị icon phím [E] khi người chơi đứng gần điểm nấp.")]
    public GameObject interactPrompt;

    [Header("Hide Position (Tùy chọn)")]
    [Tooltip("Vị trí đặt nhân vật khi ẩn nấp. Để trống sẽ dùng vị trí tâm của điểm nấp.")]
    public Transform hideAnchor;

    [Header("Giấu xác (L12 - L13)")]
    [Tooltip("Số lượng xác lính tối đa có thể giấu trong điểm nấp này.")]
    [Min(1)]
    public int maxStoredBodies = 2;

    private bool playerInRange = false;
    private int storedBodiesCount = 0;

    public bool CanStoreBody() => storedBodiesCount < maxStoredBodies;

    private void Awake()
    {
        SetPromptVisible(false);
    }

    public Vector3 GetHidePosition()
    {
        return hideAnchor != null ? hideAnchor.position : transform.position;
    }

    public void SetPromptVisible(bool visible)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(visible);
        }
    }

    public void StoreKnockedOutBody(GuardAI body)
    {
        if (body == null || !CanStoreBody()) return;

        storedBodiesCount++;
        body.HideBodyInSpot(this);
        AudioManager.Instance?.PlayHideToggle(true);
    }

    public void OnPlayerHideStateChanged(bool isHidden)
    {
        SetPromptVisible(!isHidden && playerInRange);

        if (isHidden)
        {
            GameManager.Instance?.CompleteStep1_Hide();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }
        if (player == null) return;

        playerInRange = true;
        player.SetCurrentHidingSpot(this);
        SetPromptVisible(!player.isHidden);

        GameManager.Instance?.TriggerStep1_Hide();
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

        if (player != null)
        {
            player.ClearCurrentHidingSpot(this);
        }
    }
}
