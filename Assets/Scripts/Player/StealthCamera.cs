using UnityEngine;

[RequireComponent(typeof(Camera))]
public class StealthCamera : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("PlayerController để camera bám theo. Để trống sẽ tự tìm theo tag Player.")]
    public PlayerController target;

    [Tooltip("Độ lệch vị trí camera so với nhân vật (giữ Z = -10 cho 2D).")]
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Smooth Follow")]
    [Tooltip("Thời gian làm mượt chuyển động bám theo nhân vật.")]
    [Min(0.01f)]
    public float followSmoothTime = 0.15f;

    [Tooltip("Đưa camera tới ngay vị trí nhân vật khi bắt đầu màn chơi.")]
    public bool snapOnStart = true;

    [Header("Look-Ahead")]
    [Tooltip("Khoảng nhìn trước theo hướng di chuyển của nhân vật.")]
    [Min(0f)]
    public float lookAheadDistance = 2f;

    [Tooltip("Thời gian làm mượt khi đổi hướng Look-Ahead.")]
    [Min(0.01f)]
    public float lookAheadSmoothTime = 0.25f;

    [Tooltip("Thu Look-Ahead về tâm khi nhân vật đang ẩn nấp.")]
    public bool resetLookAheadWhenHidden = true;

    [Header("Stealth Zoom (Orthographic Size)")]
    [Tooltip("Tự động lấy Orthographic Size ban đầu của Camera làm kích thước bình thường.")]
    public bool useInitialCameraSize = true;

    [Tooltip("Orthographic Size khi di chuyển bình thường (nếu tắt Use Initial Camera Size).")]
    [Min(0.5f)]
    public float normalOrthoSize = 5f;

    [Tooltip("Orthographic Size khi nhân vật đang ẩn nấp (isHidden = true).")]
    [Min(0.5f)]
    public float hiddenOrthoSize = 3.5f;

    [Tooltip("Thời gian làm mượt hiệu ứng zoom.")]
    [Min(0.01f)]
    public float zoomSmoothTime = 0.2f;

    private Camera cam;
    private Vector3 followVelocity;
    private Vector2 currentLookAhead;
    private Vector2 lookAheadVelocity;
    private float zoomVelocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.GetComponent<PlayerController>();
            }
        }

        if (cam != null && cam.orthographic && useInitialCameraSize)
        {
            normalOrthoSize = cam.orthographicSize;
        }

        if (snapOnStart && target != null)
        {
            transform.position = target.transform.position + offset;
        }
    }

    private void LateUpdate()
    {
        if (target == null || Time.deltaTime <= 0f) return;

        UpdateCameraPosition();
        UpdateCameraZoom();
    }

    private void UpdateCameraPosition()
    {
        bool suppressLookAhead = target.isHidden && resetLookAheadWhenHidden;
        Vector2 desiredLookAhead = suppressLookAhead
            ? Vector2.zero
            : target.MoveDirection * lookAheadDistance;

        currentLookAhead = Vector2.SmoothDamp(
            currentLookAhead,
            desiredLookAhead,
            ref lookAheadVelocity,
            lookAheadSmoothTime
        );

        Vector3 desiredPosition = target.transform.position + offset + (Vector3)currentLookAhead;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            followSmoothTime
        );
    }

    private void UpdateCameraZoom()
    {
        if (cam == null || !cam.orthographic) return;

        float desiredSize = target.isHidden ? hiddenOrthoSize : normalOrthoSize;
        cam.orthographicSize = Mathf.SmoothDamp(
            cam.orthographicSize,
            desiredSize,
            ref zoomVelocity,
            zoomSmoothTime
        );
    }
}
