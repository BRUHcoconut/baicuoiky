using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    [Header("Cấu hình Nhấp nháy (Tắt = Luôn bật)")]
    public bool isPulsing = false;
    public float activeDuration = 2f;
    public float inactiveDuration = 2f;
    public float startDelay = 0f;

    [Header("Tham chiếu trong Prefab")]
    public Collider2D beamTriggerCollider;
    public SpriteRenderer visualRenderer;

    private float timer;
    private float delayTimer;
    private bool isLaserOn = true;
    private bool isPermanentlyDisabled = false;

    private void Start()
    {
        delayTimer = startDelay;
        SetLaserState(true);
    }

    private void Update()
    {
        if (!isPulsing || isPermanentlyDisabled) return;

        if (delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            return;
        }

        timer += Time.deltaTime;
        float limit = isLaserOn ? activeDuration : inactiveDuration;

        if (timer >= limit)
        {
            timer = 0f;
            SetLaserState(!isLaserOn);
        }
    }

    public void SetLaserState(bool active)
    {
        isLaserOn = active;

        if (beamTriggerCollider != null)
            beamTriggerCollider.enabled = active;

        if (visualRenderer != null)
        {
            visualRenderer.color = active
                ? Color.white
                : new Color(0.55f, 0.55f, 0.55f, 0.6f);
        }
    }

    public void DisablePermanently()
    {
        isPermanentlyDisabled = true;
        SetLaserState(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckHit(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckHit(other);
    }

    private void CheckHit(Collider2D other)
    {
        if (!isLaserOn || isPermanentlyDisabled || !other.CompareTag("Player")) return;

        GameManager.Instance?.TriggerGameOver("Bạn đã chạm vào tia Laser!");
    }
}