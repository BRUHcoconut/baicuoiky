using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    [Header("Chế độ Quét (L06: 60 độ)")]
    [Tooltip("Tổng biên độ góc quét qua lại (độ). Ví dụ 60° sẽ quét ±30° quanh hướng đặt ban đầu.")]
    [Range(10f, 180f)]
    public float sweepAngle = 60f;

    [Tooltip("Tốc độ xoay quét (độ/giây).")]
    [Min(1f)]
    public float sweepSpeed = 30f;

    [Tooltip("Thời gian dừng lại ở mỗi đầu biên góc trước khi đảo chiều (giây).")]
    [Min(0f)]
    public float edgePauseDuration = 0.8f;

    [Tooltip("Bắt đầu quét theo chiều tăng góc trước.")]
    public bool startPositiveDirection = true;

    [Header("Phát hiện & Nghi ngờ (Suspicious)")]
    [Tooltip("Thời gian nghi ngờ (giây) trước khi báo động Thua cuộc.")]
    [Min(0.1f)]
    public float suspiciousDuration = 1.0f;

    [Min(0.1f)]
    public float suspicionDecayRate = 1.5f;

    [Header("Tham chiếu trực quan")]
    [Tooltip("VisionCone gắn trên Spot Light 2D con. Tự tìm trong Children nếu để trống.")]
    public VisionCone visionCone;

    [Tooltip("Icon cảnh báo [?] / [!] hiển thị khi camera phát hiện Player.")]
    public GameObject alertIcon;

    public Vector2 iconWorldOffset = new Vector2(0f, 0.8f);

    private float baseAngle;
    private float currentOffsetAngle = 0f;
    private int sweepDirection = 1;
    private float pauseTimer = 0f;

    private bool isPlayerInSight = false;
    private bool isAlert = false;
    private float suspicionTimer = 0f;

    public float SuspicionProgress => suspiciousDuration > 0f ? Mathf.Clamp01(suspicionTimer / suspiciousDuration) : 1f;

    private void Awake()
    {
        if (visionCone == null)
        {
            visionCone = GetComponentInChildren<VisionCone>();
        }
    }

    private void Start()
    {
        baseAngle = transform.eulerAngles.z;
        sweepDirection = startPositiveDirection ? 1 : -1;

        if (alertIcon != null)
        {
            alertIcon.SetActive(false);
        }

        if (visionCone != null)
        {
            visionCone.SetStateVisual(GuardAI.GuardState.Normal, 0f);
        }
    }

    private void Update()
    {
        if (isAlert || Time.timeScale <= 0f) return;

        UpdateSuspicion();

        if (!isPlayerInSight && suspicionTimer <= 0f)
        {
            UpdateSweep();
        }

        UpdateVisuals();
    }

    private void LateUpdate()
    {
        if (alertIcon != null && alertIcon.activeSelf)
        {
            alertIcon.transform.position = transform.position + (Vector3)iconWorldOffset;
            alertIcon.transform.rotation = Quaternion.identity;
        }
    }

    public void SetPlayerInSight(bool inSight)
    {
        isPlayerInSight = inSight;
    }

    private void UpdateSweep()
    {
        float halfAngle = sweepAngle * 0.5f;

        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
            return;
        }

        currentOffsetAngle += sweepDirection * sweepSpeed * Time.deltaTime;

        if (currentOffsetAngle >= halfAngle)
        {
            currentOffsetAngle = halfAngle;
            sweepDirection = -1;
            pauseTimer = edgePauseDuration;
        }
        else if (currentOffsetAngle <= -halfAngle)
        {
            currentOffsetAngle = -halfAngle;
            sweepDirection = 1;
            pauseTimer = edgePauseDuration;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, baseAngle + currentOffsetAngle);
    }

    private void UpdateSuspicion()
    {
        if (isPlayerInSight)
        {
            if (suspicionTimer <= 0f)
            {
                AudioManager.Instance?.PlaySuspicious();
            }
            suspicionTimer += Time.deltaTime;
            if (suspicionTimer >= suspiciousDuration)
            {
                TriggerAlarm();
            }
        }
        else if (suspicionTimer > 0f)
        {
            suspicionTimer = Mathf.Max(0f, suspicionTimer - suspicionDecayRate * Time.deltaTime);
        }
    }

    private void TriggerAlarm()
    {
        isAlert = true;
        suspicionTimer = suspiciousDuration;
        UpdateVisuals();
        AudioManager.Instance?.PlayAlert();

        GameManager.Instance?.TriggerGameOver("Bạn đã bị camera an ninh phát hiện!");
    }

    private void UpdateVisuals()
    {
        bool isSuspicious = !isAlert && (isPlayerInSight || suspicionTimer > 0f);

        if (visionCone != null)
        {
            if (isAlert)
            {
                visionCone.SetStateVisual(GuardAI.GuardState.Alert, 1f);
            }
            else if (isSuspicious)
            {
                visionCone.SetStateVisual(GuardAI.GuardState.Suspicious, SuspicionProgress);
            }
            else
            {
                visionCone.SetStateVisual(GuardAI.GuardState.Normal, 0f);
            }
        }

        if (alertIcon != null)
        {
            bool showIcon = isAlert || isSuspicious;
            if (alertIcon.activeSelf != showIcon)
            {
                alertIcon.SetActive(showIcon);
            }
        }
    }
}
