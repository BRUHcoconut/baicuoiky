using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;

    [Header("Rotation Offset")]
    public float rotationOffset = 0f;

    [Header("Stealth State")]
    public bool isHidden = false;

    [Range(0f, 1f)]
    [Tooltip("Độ mờ của sprite nhân vật khi đang ẩn nấp.")]
    public float hiddenAlpha = 0.3f;

    [Header("Stealth Takedown [F] & Drag Body [G] (L11 - L14)")]
    [Min(0.5f)]
    public float takedownRange = 1.6f;

    [Range(-1f, 0f)]
    [Tooltip("Ngưỡng tích vô hướng xác định đứng sau lưng lính (-0.2 ~ vùng 155° phía sau).")]
    public float rearDotThreshold = -0.2f;

    [Min(0.5f)]
    public float dragRange = 1.6f;

    [Range(0.3f, 1f)]
    public float dragSpeedMultiplier = 0.65f;

    [Min(0.2f)]
    public float dragFollowDistance = 0.6f;

    [Header("Audio")]
    [Min(0.1f)]
    public float footstepInterval = 0.35f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;
    private Vector2 lastFacingDirection = Vector2.right;

    private HidingSpot currentSpot;
    private AudioTerminal currentAudioTerminal;
    private HackServerTerminal currentHackTerminal;

    private GuardAI draggedBody;
    private readonly HashSet<KeyColor> collectedKeycards = new HashSet<KeyColor>();
    private float footstepTimer = 0f;

    public Vector2 MoveDirection => isHidden ? Vector2.zero : moveInput;
    public HidingSpot CurrentSpot => currentSpot;
    public bool IsDraggingBody => draggedBody != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Time.timeScale > 0f)
        {
            HandleInteractInputs();
            HandleStealthCombatInputs();
        }
        else if (Input.GetKeyDown(KeyCode.E) && currentSpot != null)
        {
            ToggleHide();
        }

        if (isHidden)
        {
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        if (moveInput.sqrMagnitude > 0.01f)
        {
            lastFacingDirection = moveInput.normalized;
            float targetAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, targetAngle + rotationOffset);

            if (Time.timeScale > 0f)
            {
                footstepTimer -= Time.deltaTime;
                if (footstepTimer <= 0f)
                {
                    AudioManager.Instance?.PlayFootstep();
                    footstepTimer = footstepInterval;
                }
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        UpdateDraggedBodyPosition();
    }

    private void FixedUpdate()
    {
        if (!isHidden)
        {
            float effectiveSpeed = draggedBody != null ? moveSpeed * dragSpeedMultiplier : moveSpeed;
            rb.linearVelocity = moveInput * effectiveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void HandleInteractInputs()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (draggedBody != null && currentSpot != null && currentSpot.CanStoreBody())
            {
                currentSpot.StoreKnockedOutBody(draggedBody);
                draggedBody = null;
                return;
            }

            if (currentSpot != null && draggedBody == null)
            {
                ToggleHide();
                return;
            }

            if (!isHidden && currentAudioTerminal != null)
            {
                currentAudioTerminal.ActivateTerminal();
                return;
            }
        }

        if (!isHidden && currentHackTerminal != null)
        {
            if (Input.GetKey(KeyCode.E))
            {
                currentHackTerminal.TickHack(Time.deltaTime);
            }
            else
            {
                currentHackTerminal.ResetHackProgress();
            }
        }
    }

    private void HandleStealthCombatInputs()
    {
        if (isHidden) return;

        if (draggedBody == null && Input.GetKeyDown(KeyCode.F))
        {
            TryStealthTakedown();
        }

        if (Input.GetKey(KeyCode.G))
        {
            if (draggedBody == null)
            {
                TryStartDraggingBody();
            }
        }
        else if (draggedBody != null)
        {
            ReleaseOrStoreBody();
        }
    }

    private void TryStealthTakedown()
    {
        GuardAI[] guards = FindObjectsByType<GuardAI>();
        GuardAI bestTarget = null;
        float closestDist = takedownRange;

        foreach (GuardAI guard in guards)
        {
            if (guard == null || !guard.CanBeTakenDown || guard.IsPlayerCurrentlyInSight) continue;

            float dist = Vector2.Distance(transform.position, guard.transform.position);
            if (dist <= closestDist && guard.IsPositionBehind(transform.position, rearDotThreshold))
            {
                closestDist = dist;
                bestTarget = guard;
            }
        }

        if (bestTarget != null && bestTarget.TryKnockOut())
        {
            AudioManager.Instance?.PlayTakedown();
            bestTarget.gameObject.SetActive(false);
        }
    }

    private void TryStartDraggingBody()
    {
        GuardAI closestBody = null;
        float closestDist = dragRange;

        for (int i = 0; i < GuardAI.KnockedOutGuards.Count; i++)
        {
            GuardAI body = GuardAI.KnockedOutGuards[i];
            if (body == null || body.IsBodyHidden || !body.gameObject.activeInHierarchy) continue;

            float dist = Vector2.Distance(transform.position, body.transform.position);
            if (dist <= closestDist)
            {
                closestDist = dist;
                closestBody = body;
            }
        }

        if (closestBody != null)
        {
            draggedBody = closestBody;
            draggedBody.SetBeingDragged(true);
        }
    }

    private void UpdateDraggedBodyPosition()
    {
        if (draggedBody == null) return;

        Vector2 targetBodyPos = (Vector2)transform.position - lastFacingDirection * dragFollowDistance;
        draggedBody.transform.position = Vector2.Lerp(
            draggedBody.transform.position,
            targetBodyPos,
            Time.deltaTime * 15f
        );
    }

    private void ReleaseOrStoreBody()
    {
        if (draggedBody == null) return;

        if (currentSpot != null && currentSpot.CanStoreBody())
        {
            currentSpot.StoreKnockedOutBody(draggedBody);
        }
        else
        {
            draggedBody.SetBeingDragged(false);
        }

        draggedBody = null;
    }

    public void SetCurrentHidingSpot(HidingSpot spot)
    {
        if (currentSpot != null && currentSpot != spot)
        {
            currentSpot.SetPromptVisible(false);
        }

        currentSpot = spot;
    }

    public void ClearCurrentHidingSpot(HidingSpot spot)
    {
        if (currentSpot != spot) return;

        if (isHidden)
        {
            SetHidden(false);
        }

        currentSpot = null;
    }

    public void SetCurrentAudioTerminal(AudioTerminal terminal)
    {
        if (currentAudioTerminal != null && currentAudioTerminal != terminal)
        {
            currentAudioTerminal.SetPromptVisible(false);
        }

        currentAudioTerminal = terminal;
    }

    public void ClearCurrentAudioTerminal(AudioTerminal terminal)
    {
        if (currentAudioTerminal == terminal)
        {
            currentAudioTerminal = null;
        }
    }

    public void SetCurrentHackTerminal(HackServerTerminal terminal)
    {
        if (currentHackTerminal != null && currentHackTerminal != terminal)
        {
            currentHackTerminal.SetPromptVisible(false);
            currentHackTerminal.ResetHackProgress();
        }

        currentHackTerminal = terminal;
    }

    public void ClearCurrentHackTerminal(HackServerTerminal terminal)
    {
        if (currentHackTerminal == terminal)
        {
            currentHackTerminal = null;
        }
    }

    public void CollectKeycard(KeyColor color)
    {
        collectedKeycards.Add(color);
    }

    public bool HasKeycard(KeyColor color)
    {
        return collectedKeycards.Contains(color);
    }

    public void ConsumeKeycard(KeyColor color)
    {
        collectedKeycards.Remove(color);
    }

    public bool HasKeycard(string keycardId)
    {
        if (Enum.TryParse(keycardId, true, out KeyColor parsedColor))
        {
            return collectedKeycards.Contains(parsedColor);
        }
        return false;
    }

    private void ToggleHide()
    {
        bool nextState = !isHidden;
        SetHidden(nextState);
        AudioManager.Instance?.PlayHideToggle(nextState);

        if (nextState && currentSpot != null)
        {
            transform.position = currentSpot.GetHidePosition();
        }

        if (currentSpot != null)
        {
            currentSpot.OnPlayerHideStateChanged(nextState);
        }
    }

    public void SetHidden(bool hidden)
    {
        isHidden = hidden;
        AudioManager.Instance?.SetHiddenAudioState(hidden);

        if (hidden)
        {
            moveInput = Vector2.zero;
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }

        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = hidden ? hiddenAlpha : 1.0f;
            spriteRenderer.color = c;
        }
    }
}
