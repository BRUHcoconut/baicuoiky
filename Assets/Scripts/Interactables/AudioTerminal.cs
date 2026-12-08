using System.Collections;
using UnityEngine;

public class AudioTerminal : MonoBehaviour
{
    [Header("Sóng âm & Phạm vi dụ lính")]
    [Tooltip("Bán kính truyền sóng âm (đơn vị Unity).")]
    [Min(1f)]
    public float soundRadius = 8f;

    [Tooltip("Thời gian hồi trước khi kích hoạt lại thiết bị (giây).")]
    [Min(0.5f)]
    public float cooldownDuration = 4f;

    [Header("Giao diện & Hiệu ứng Sóng âm")]
    [Tooltip("GameObject hiển thị icon phím [E] khi Player đứng gần.")]
    public GameObject interactPrompt;

    [Tooltip("(Tùy chọn) Transform vòng tròn sprite mở rộng khi phát sóng âm.")]
    public Transform customWaveVisual;

    [Tooltip("Tự động vẽ vòng tròn sóng âm mở rộng bằng LineRenderer nếu không gán Custom Wave Visual.")]
    public bool useProceduralWaveRing = true;

    public Color waveColor = new Color(0f, 0.9f, 1f, 0.85f);

    [Min(0.1f)]
    public float waveExpandDuration = 0.6f;

    [Range(16, 72)]
    public int ringSegments = 40;

    private bool playerInRange = false;
    private bool isOnCooldown = false;
    private PlayerController currentPlayer;
    private LineRenderer ringRenderer;
    private Coroutine waveCoroutine;

    private void Awake()
    {
        SetPromptVisible(false);

        if (customWaveVisual != null)
        {
            customWaveVisual.gameObject.SetActive(false);
        }

        if (useProceduralWaveRing)
        {
            SetupProceduralRing();
        }
    }

    private void SetupProceduralRing()
    {
        ringRenderer = GetComponent<LineRenderer>();
        if (ringRenderer == null)
        {
            ringRenderer = gameObject.AddComponent<LineRenderer>();
        }

        ringRenderer.useWorldSpace = false;
        ringRenderer.loop = true;
        ringRenderer.positionCount = ringSegments;
        ringRenderer.startWidth = 0.08f;
        ringRenderer.endWidth = 0.08f;
        ringRenderer.material = new Material(Shader.Find("Sprites/Default"));
        ringRenderer.startColor = waveColor;
        ringRenderer.endColor = waveColor;
        ringRenderer.sortingOrder = 10;
        ringRenderer.enabled = false;
    }

    public void SetPromptVisible(bool visible)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(visible && !isOnCooldown);
        }
    }

    public void ActivateTerminal()
    {
        if (isOnCooldown) return;

        AudioManager.Instance?.PlayDistract();
        AlertNearbyGuards();

        if (waveCoroutine != null)
        {
            StopCoroutine(waveCoroutine);
        }
        waveCoroutine = StartCoroutine(PlayWaveAndCooldownRoutine());
    }

    private void AlertNearbyGuards()
    {
        GuardAI[] allGuards = FindObjectsByType<GuardAI>();
        Vector2 origin = transform.position;

        foreach (GuardAI guard in allGuards)
        {
            if (guard == null) continue;

            float dist = Vector2.Distance(origin, guard.transform.position);
            if (dist <= soundRadius)
            {
                guard.InvestigateSound(origin);
            }
        }
    }

    private IEnumerator PlayWaveAndCooldownRoutine()
    {
        isOnCooldown = true;
        SetPromptVisible(false);

        if (customWaveVisual != null)
        {
            customWaveVisual.gameObject.SetActive(true);
            customWaveVisual.localScale = Vector3.zero;
        }
        else if (ringRenderer != null)
        {
            ringRenderer.enabled = true;
        }

        float elapsed = 0f;
        while (elapsed < waveExpandDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / waveExpandDuration);
            float currentRadius = Mathf.Lerp(0.2f, soundRadius, t);

            if (customWaveVisual != null)
            {
                float diameter = currentRadius * 2f;
                customWaveVisual.localScale = new Vector3(diameter, diameter, 1f);
            }
            else if (ringRenderer != null)
            {
                DrawRing(currentRadius);
                Color c = waveColor;
                c.a = waveColor.a * (1f - t);
                ringRenderer.startColor = c;
                ringRenderer.endColor = c;
            }

            yield return null;
        }

        if (customWaveVisual != null)
        {
            customWaveVisual.gameObject.SetActive(false);
        }
        if (ringRenderer != null)
        {
            ringRenderer.enabled = false;
        }

        float remainingCooldown = Mathf.Max(0f, cooldownDuration - waveExpandDuration);
        if (remainingCooldown > 0f)
        {
            yield return new WaitForSeconds(remainingCooldown);
        }

        isOnCooldown = false;
        if (playerInRange && currentPlayer != null && !currentPlayer.isHidden)
        {
            SetPromptVisible(true);
        }
    }

    private void DrawRing(float radius)
    {
        float step = (Mathf.PI * 2f) / ringSegments;
        for (int i = 0; i < ringSegments; i++)
        {
            float angle = i * step;
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;
            ringRenderer.SetPosition(i, new Vector3(x, y, 0f));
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
        currentPlayer = player;
        player.SetCurrentAudioTerminal(this);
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

        if (player != null)
        {
            player.ClearCurrentAudioTerminal(this);
            if (currentPlayer == player)
            {
                currentPlayer = null;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 0.9f, 1f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, soundRadius);
    }
}
