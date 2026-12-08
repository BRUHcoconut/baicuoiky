using System.Collections.Generic;
using UnityEngine;

public class GuardAI : MonoBehaviour
{
    public enum GuardBehaviorMode
    {
        Static,
        RotatingSentry,
        Patrol
    }

    public enum GuardType
    {
        Standard,
        PairedSentry,
        HeavyEnforcer
    }

    public enum GuardState
    {
        Normal,
        Suspicious,
        Investigating,
        Alert,
        KnockedOut
    }

    public static readonly List<GuardAI> KnockedOutGuards = new List<GuardAI>();

    [Header("Phân loại & Chế độ hoạt động")]
    public GuardType guardType = GuardType.Standard;
    public GuardBehaviorMode behaviorMode = GuardBehaviorMode.Static;

    [Tooltip("Bù góc xoay nếu sprite lính không hướng sang phải (+X) mặc định.")]
    public float rotationOffset = 0f;

    [Tooltip("Tốc độ xoay mặt của lính (độ/giây).")]
    [Min(1f)]
    public float rotateSpeed = 180f;

    [Header("Cấu hình Biến thể (L12 & L14)")]
    [Tooltip("(L12 - PairedSentry) Lính đồng đội đi cặp (tùy chọn).")]
    public GuardAI partnerGuard;

    [Tooltip("(L14 - HeavyEnforcer) Hệ số tốc độ di chuyển (chậm hơn lính thường).")]
    [Range(0.3f, 1f)]
    public float heavySpeedMultiplier = 0.6f;

    [Tooltip("(L14 - HeavyEnforcer) Hệ số mở rộng góc nón tầm nhìn.")]
    [Min(1f)]
    public float heavyVisionWidthScale = 1.4f;

    [Tooltip("(L14 - HeavyEnforcer) Hệ số mở rộng tầm xa nón tầm nhìn.")]
    [Min(1f)]
    public float heavyVisionRangeScale = 1.25f;

    [Tooltip("(L14) Prefab thẻ từ rơi ra khi lính bị hạ gục.")]
    public GameObject dropKeycardPrefab;

    [Header("Rotating Sentry (Dùng cho L02)")]
    [Tooltip("Danh sách góc xoay tuần tự (độ). Ví dụ: [0, 90] để canh nhịp xoay 90°.")]
    public float[] scanAngles = new float[] { 0f, 90f };

    [Tooltip("Thời gian dừng quan sát tại mỗi góc (giây).")]
    [Min(0.1f)]
    public float holdAngleDuration = 2.0f;

    [Header("Patrol Waypoints (Dùng cho L03 - L05, L12 - L14)")]
    public Transform[] waypoints;

    [Min(0.1f)]
    public float moveSpeed = 2.2f;

    [Min(0f)]
    public float waypointWaitTime = 1.0f;

    [Tooltip("Bật để đi qua lại (A -> B -> C -> B -> A) thay vì quay vòng về A.")]
    public bool pingPongPatrol = false;

    [Min(0.05f)]
    public float waypointReachDistance = 0.1f;

    [Header("Phát hiện & Nghi ngờ (Suspicious)")]
    [Tooltip("Thời gian nghi ngờ (giây) trước khi báo động Thua cuộc.")]
    [Min(0.1f)]
    public float suspiciousDuration = 1.0f;

    [Tooltip("Tốc độ giảm thanh nghi ngờ khi Player kịp khuất tầm nhìn hoặc ẩn nấp.")]
    [Min(0.1f)]
    public float suspicionDecayRate = 1.5f;

    [Header("Điều tra âm thanh (Dùng cho L07 - AudioTerminal)")]
    [Min(0.1f)]
    public float investigateSpeed = 2.5f;

    [Tooltip("Thời gian lính đứng kiểm tra tại vị trí phát tiếng động (giây).")]
    [Min(0.5f)]
    public float investigateWaitTime = 3.0f;

    [Header("Tham chiếu trực quan (Inspector)")]
    [Tooltip("Component VisionCone gắn ở object con (Spot Light 2D). Tự tìm nếu để trống.")]
    public VisionCone visionCone;

    [Tooltip("Icon cảnh báo [?] / [!] hiển thị phía trên đầu lính khi nghi ngờ hoặc điều tra.")]
    public GameObject alertIcon;

    [Tooltip("Vị trí lệch của icon cảnh báo so với tâm lính (World Space).")]
    public Vector2 iconWorldOffset = new Vector2(0f, 0.9f);

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private GuardState currentState = GuardState.Normal;
    private GuardState stateBeforeSuspicion = GuardState.Normal;

    private Vector2 homePosition;
    private float homeAngle;

    private int currentAngleIndex = 0;
    private float angleHoldTimer = 0f;

    private int currentWaypointIndex = 0;
    private int patrolDirection = 1;
    private float waypointWaitTimer = 0f;

    private bool isPlayerInSight = false;
    private Vector2 lastSeenPlayerPosition;
    private float suspicionTimer = 0f;

    private Vector2 investigateTarget;
    private float investigateTimer = 0f;
    private bool isWaitingAtSound = false;

    private bool isBodyHidden = false;
    private bool isBeingDragged = false;
    private bool hasDroppedLoot = false;

    public GuardState CurrentState => currentState;
    public bool IsKnockedOut => currentState == GuardState.KnockedOut;
    public bool IsBodyHidden => isBodyHidden;
    public bool IsBeingDragged => isBeingDragged;
    public bool IsPlayerCurrentlyInSight => isPlayerInSight;
    public bool CanBeTakenDown => guardType != GuardType.HeavyEnforcer
                               && currentState != GuardState.KnockedOut
                               && currentState != GuardState.Alert;

    public float SuspicionProgress => suspiciousDuration > 0f ? Mathf.Clamp01(suspicionTimer / suspiciousDuration) : 1f;

    private float EffectiveMoveSpeed =>
        guardType == GuardType.HeavyEnforcer ? moveSpeed * heavySpeedMultiplier : moveSpeed;

    private float EffectiveInvestigateSpeed =>
        guardType == GuardType.HeavyEnforcer ? investigateSpeed * heavySpeedMultiplier : investigateSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (visionCone == null)
        {
            visionCone = GetComponentInChildren<VisionCone>();
        }
    }

    private void Start()
    {
        homePosition = transform.position;
        homeAngle = transform.eulerAngles.z - rotationOffset;

        if (alertIcon != null)
        {
            alertIcon.SetActive(false);
        }

        if (visionCone != null)
        {
            if (guardType == GuardType.HeavyEnforcer)
            {
                visionCone.ApplyVisionScale(heavyVisionWidthScale, heavyVisionRangeScale);
            }
            visionCone.SetStateVisual(GuardState.Normal, 0f);
        }
    }

    private void OnDestroy()
    {
        KnockedOutGuards.Remove(this);
    }

    private void Update()
    {
        if (currentState == GuardState.Alert || currentState == GuardState.KnockedOut || Time.timeScale <= 0f)
        {
            return;
        }

        UpdateSuspicionLogic();

        switch (currentState)
        {
            case GuardState.Normal:
                UpdateNormalBehavior();
                break;

            case GuardState.Suspicious:
                RotateTowardsPosition(lastSeenPlayerPosition);
                break;

            case GuardState.Investigating:
                UpdateInvestigatingBehavior();
                break;
        }

        UpdateVisualFeedback();
    }

    private void LateUpdate()
    {
        if (alertIcon != null && alertIcon.activeSelf)
        {
            alertIcon.transform.position = transform.position + (Vector3)iconWorldOffset;
            alertIcon.transform.rotation = Quaternion.identity;
        }
    }

    public Vector2 GetFacingDirection()
    {
        float rad = (transform.eulerAngles.z - rotationOffset) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    public bool IsPositionBehind(Vector2 worldPos, float rearDotThreshold = -0.2f)
    {
        Vector2 toPos = worldPos - (Vector2)transform.position;
        if (toPos.sqrMagnitude < 0.0001f) return false;

        float dot = Vector2.Dot(GetFacingDirection(), toPos.normalized);
        return dot <= rearDotThreshold;
    }

    public bool TryKnockOut()
    {
        if (!CanBeTakenDown) return false;

        currentState = GuardState.KnockedOut;
        isPlayerInSight = false;
        suspicionTimer = 0f;

        if (!KnockedOutGuards.Contains(this))
        {
            KnockedOutGuards.Add(this);
        }

        if (visionCone != null)
        {
            visionCone.gameObject.SetActive(false);
        }

        if (alertIcon != null)
        {
            alertIcon.SetActive(false);
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + 90f);
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 0.65f;
            spriteRenderer.color = c;
        }

        if (!hasDroppedLoot && dropKeycardPrefab != null)
        {
            hasDroppedLoot = true;
            Instantiate(dropKeycardPrefab, transform.position, Quaternion.identity);
        }

        return true;
    }

    public void SetBeingDragged(bool dragging)
    {
        if (!IsKnockedOut || isBodyHidden) return;
        isBeingDragged = dragging;
    }

    public void HideBodyInSpot(HidingSpot spot)
    {
        if (!IsKnockedOut) return;

        isBeingDragged = false;
        isBodyHidden = true;
        KnockedOutGuards.Remove(this);

        if (spot != null)
        {
            transform.position = spot.GetHidePosition();
        }

        gameObject.SetActive(false);
    }

    public void OnSpottedKnockedOutBody(GuardAI body)
    {
        if (currentState == GuardState.Alert || currentState == GuardState.KnockedOut) return;

        TriggerAlert("Lính gác phát hiện đồng đội bị hạ gục!");
    }

    public void SetPlayerInSight(bool inSight, Vector2 playerPosition)
    {
        if (IsKnockedOut) return;

        isPlayerInSight = inSight;
        if (inSight)
        {
            lastSeenPlayerPosition = playerPosition;
        }
    }

    public void InvestigateSound(Vector2 soundPosition)
    {
        if (currentState == GuardState.Alert || currentState == GuardState.KnockedOut) return;

        investigateTarget = soundPosition;
        isWaitingAtSound = false;
        investigateTimer = 0f;

        if (currentState != GuardState.Suspicious)
        {
            currentState = GuardState.Investigating;
        }
        else
        {
            stateBeforeSuspicion = GuardState.Investigating;
        }
    }

    private void UpdateSuspicionLogic()
    {
        if (isPlayerInSight)
        {
            if (currentState != GuardState.Suspicious)
            {
                stateBeforeSuspicion = currentState;
                currentState = GuardState.Suspicious;
                AudioManager.Instance?.PlaySuspicious();
            }

            suspicionTimer += Time.deltaTime;
            if (suspicionTimer >= suspiciousDuration)
            {
                TriggerAlert("Bạn đã bị lính gác phát hiện!");
            }
        }
        else if (currentState == GuardState.Suspicious)
        {
            suspicionTimer -= suspicionDecayRate * Time.deltaTime;
            if (suspicionTimer <= 0f)
            {
                suspicionTimer = 0f;
                currentState = stateBeforeSuspicion;
            }
        }
    }

    private void UpdateNormalBehavior()
    {
        switch (behaviorMode)
        {
            case GuardBehaviorMode.Static:
                ReturnHomeAndFace(homeAngle);
                break;

            case GuardBehaviorMode.RotatingSentry:
                UpdateRotatingSentry();
                break;

            case GuardBehaviorMode.Patrol:
                UpdatePatrol();
                break;
        }
    }

    private void ReturnHomeAndFace(float targetBaseAngle)
    {
        float distanceToHome = Vector2.Distance(transform.position, homePosition);
        if (distanceToHome > waypointReachDistance)
        {
            MoveTowards(homePosition, EffectiveMoveSpeed);
            RotateTowardsPosition(homePosition);
        }
        else
        {
            RotateTowardsAngle(targetBaseAngle);
        }
    }

    private void UpdateRotatingSentry()
    {
        if (Vector2.Distance(transform.position, homePosition) > waypointReachDistance)
        {
            MoveTowards(homePosition, EffectiveMoveSpeed);
            RotateTowardsPosition(homePosition);
            return;
        }

        if (scanAngles == null || scanAngles.Length == 0)
        {
            RotateTowardsAngle(homeAngle);
            return;
        }

        float targetAngle = scanAngles[currentAngleIndex % scanAngles.Length];
        float desiredZ = targetAngle + rotationOffset;
        float currentZ = transform.eulerAngles.z;

        if (Mathf.Abs(Mathf.DeltaAngle(currentZ, desiredZ)) > 0.5f)
        {
            RotateTowardsAngle(targetAngle);
        }
        else
        {
            angleHoldTimer += Time.deltaTime;
            if (angleHoldTimer >= holdAngleDuration)
            {
                angleHoldTimer = 0f;
                currentAngleIndex = (currentAngleIndex + 1) % scanAngles.Length;
            }
        }
    }

    private void UpdatePatrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform targetWp = waypoints[currentWaypointIndex];
        if (targetWp == null) return;

        Vector2 targetPos = targetWp.position;
        float distance = Vector2.Distance(transform.position, targetPos);

        if (distance > waypointReachDistance)
        {
            MoveTowards(targetPos, EffectiveMoveSpeed);
            RotateTowardsPosition(targetPos);
        }
        else
        {
            waypointWaitTimer += Time.deltaTime;
            if (waypointWaitTimer >= waypointWaitTime)
            {
                waypointWaitTimer = 0f;
                AdvanceWaypointIndex();
            }
        }
    }

    private void AdvanceWaypointIndex()
    {
        if (waypoints.Length <= 1) return;

        if (pingPongPatrol)
        {
            int nextIndex = currentWaypointIndex + patrolDirection;
            if (nextIndex >= waypoints.Length || nextIndex < 0)
            {
                patrolDirection *= -1;
                nextIndex = currentWaypointIndex + patrolDirection;
            }
            currentWaypointIndex = Mathf.Clamp(nextIndex, 0, waypoints.Length - 1);
        }
        else
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    private void UpdateInvestigatingBehavior()
    {
        if (!isWaitingAtSound)
        {
            float distance = Vector2.Distance(transform.position, investigateTarget);
            if (distance > waypointReachDistance)
            {
                MoveTowards(investigateTarget, EffectiveInvestigateSpeed);
                RotateTowardsPosition(investigateTarget);
            }
            else
            {
                isWaitingAtSound = true;
                investigateTimer = 0f;
            }
        }
        else
        {
            investigateTimer += Time.deltaTime;
            if (investigateTimer >= investigateWaitTime)
            {
                isWaitingAtSound = false;
                investigateTimer = 0f;
                currentState = GuardState.Normal;
            }
        }
    }

    private void TriggerAlert(string reason)
    {
        if (currentState == GuardState.Alert) return;

        currentState = GuardState.Alert;
        suspicionTimer = suspiciousDuration;
        UpdateVisualFeedback();
        AudioManager.Instance?.PlayAlert();

        GameManager.Instance?.TriggerGameOver(reason);
    }

    private void UpdateVisualFeedback()
    {
        if (visionCone != null)
        {
            visionCone.SetStateVisual(currentState, SuspicionProgress);
        }

        if (alertIcon != null)
        {
            bool showIcon = currentState == GuardState.Suspicious
                         || currentState == GuardState.Investigating
                         || currentState == GuardState.Alert;
            if (alertIcon.activeSelf != showIcon)
            {
                alertIcon.SetActive(showIcon);
            }
        }
    }

    private void MoveTowards(Vector2 targetPosition, float speed)
    {
        Vector2 nextPos = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        if (rb != null)
        {
            rb.MovePosition(nextPos);
        }
        else
        {
            transform.position = nextPos;
        }
    }

    private void RotateTowardsPosition(Vector2 targetPosition)
    {
        Vector2 dir = targetPosition - (Vector2)transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        RotateTowardsAngle(targetAngle);
    }

    private void RotateTowardsAngle(float baseAngle)
    {
        float desiredZ = baseAngle + rotationOffset;
        float nextZ = Mathf.MoveTowardsAngle(transform.eulerAngles.z, desiredZ, rotateSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, nextZ);
    }

    private void OnDrawGizmosSelected()
    {
        if (behaviorMode == GuardBehaviorMode.Patrol && waypoints != null && waypoints.Length > 1)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                if (waypoints[i] != null && waypoints[i + 1] != null)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                }
            }
            if (!pingPongPatrol && waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
            {
                Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
            }
        }
    }
}
