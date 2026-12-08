using UnityEngine;
using UnityEngine.Rendering.Universal;

public class VisionCone : MonoBehaviour
{
    [Header("Tham chiếu")]
    [Tooltip("GuardAI ở object cha (nếu là lính gác). Tự tìm trong Parent nếu để trống.")]
    public GuardAI guardAI;

    [Tooltip("SecurityCamera ở object cha (nếu là camera L06). Tự tìm trong Parent nếu để trống.")]
    public SecurityCamera securityCamera;

    [Tooltip("Layer vật cản (Tường/Thùng/Cột) che khuất tầm nhìn. Để Nothing nếu chỉ dùng Trigger.")]
    public LayerMask obstacleMask;

    [Header("Màu sắc Nón tầm nhìn")]
    public Color normalColor = new Color(1f, 0.843f, 0f, 1f);
    public Color suspiciousColor = new Color(1f, 0.45f, 0f, 1f);
    public Color alertColor = new Color(1f, 0.15f, 0.15f, 1f);

    private Light2D coneLight;
    private SpriteRenderer coneSprite;
    private Collider2D coneCollider;
    private PlayerController trackedPlayer;

    private void Awake()
    {
        if (guardAI == null)
        {
            guardAI = GetComponentInParent<GuardAI>();
        }

        if (securityCamera == null)
        {
            securityCamera = GetComponentInParent<SecurityCamera>();
        }

        coneLight = GetComponent<Light2D>();
        coneSprite = GetComponent<SpriteRenderer>();
        coneCollider = GetComponent<Collider2D>();
        ApplyColor(normalColor);
    }

    private void FixedUpdate()
    {
        CheckPlayerVisibility();
        CheckKnockedOutBodies();
    }

    private void CheckPlayerVisibility()
    {
        if (trackedPlayer == null)
        {
            NotifySightLost();
            return;
        }

        bool canSee = !trackedPlayer.isHidden && HasLineOfSight(trackedPlayer.transform.position);

        if (guardAI != null)
        {
            guardAI.SetPlayerInSight(canSee, trackedPlayer.transform.position);
        }
        else if (securityCamera != null)
        {
            securityCamera.SetPlayerInSight(canSee);
        }
        else if (canSee)
        {
            TriggerFallbackGameOver();
        }
    }

    private void CheckKnockedOutBodies()
    {
        if (guardAI == null || guardAI.IsKnockedOut || guardAI.CurrentState == GuardAI.GuardState.Alert)
        {
            return;
        }

        if (coneCollider == null || GuardAI.KnockedOutGuards.Count == 0)
        {
            return;
        }

        for (int i = 0; i < GuardAI.KnockedOutGuards.Count; i++)
        {
            GuardAI body = GuardAI.KnockedOutGuards[i];
            if (body == null || body == guardAI || body.IsBodyHidden) continue;

            if (coneCollider.OverlapPoint(body.transform.position) && HasLineOfSight(body.transform.position))
            {
                guardAI.OnSpottedKnockedOutBody(body);
                return;
            }
        }
    }

    private void NotifySightLost()
    {
        if (guardAI != null)
        {
            guardAI.SetPlayerInSight(false, Vector2.zero);
        }

        if (securityCamera != null)
        {
            securityCamera.SetPlayerInSight(false);
        }
    }

    public void ApplyVisionScale(float widthScale, float rangeScale)
    {
        if (coneLight != null)
        {
            coneLight.pointLightInnerAngle = Mathf.Clamp(coneLight.pointLightInnerAngle * widthScale, 10f, 160f);
            coneLight.pointLightOuterAngle = Mathf.Clamp(coneLight.pointLightOuterAngle * widthScale, 10f, 160f);
            coneLight.pointLightInnerRadius *= rangeScale;
            coneLight.pointLightOuterRadius *= rangeScale;
        }

        Vector3 scale = transform.localScale;
        transform.localScale = new Vector3(scale.x * widthScale, scale.y * rangeScale, scale.z);
    }

    public void SetStateVisual(GuardAI.GuardState state, float suspicionProgress)
    {
        switch (state)
        {
            case GuardAI.GuardState.Suspicious:
                ApplyColor(Color.Lerp(suspiciousColor, alertColor, Mathf.Clamp01(suspicionProgress)));
                break;

            case GuardAI.GuardState.Alert:
                ApplyColor(alertColor);
                break;

            default:
                ApplyColor(normalColor);
                break;
        }
    }

    private void ApplyColor(Color targetColor)
    {
        if (coneLight != null)
        {
            coneLight.color = targetColor;
        }

        if (coneSprite != null)
        {
            coneSprite.color = targetColor;
        }
    }

    private bool HasLineOfSight(Vector2 targetPosition)
    {
        if (obstacleMask.value == 0) return true;

        Vector2 origin = transform.parent != null ? (Vector2)transform.parent.position : (Vector2)transform.position;
        if (guardAI != null) origin = guardAI.transform.position;
        else if (securityCamera != null) origin = securityCamera.transform.position;

        Vector2 toTarget = targetPosition - origin;
        float distance = toTarget.magnitude;

        if (distance <= 0.001f) return true;

        RaycastHit2D hit = Physics2D.Raycast(origin, toTarget / distance, distance, obstacleMask);
        return hit.collider == null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }

        if (player != null)
        {
            trackedPlayer = player;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }

        if (player != null && player == trackedPlayer)
        {
            trackedPlayer = null;
            NotifySightLost();
        }
    }

    private void TriggerFallbackGameOver()
    {
        GameManager.Instance?.TriggerGameOver("Bạn đã bị lính gác phát hiện!");
    }
}
