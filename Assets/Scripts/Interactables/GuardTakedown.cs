using UnityEngine;

public class GuardTakedown : MonoBehaviour
{
    [Header("Cấu hình hạ gục")]
    public bool canBeEliminated = true;
    public KeyCode takedownKey = KeyCode.F;
    public float takedownRange = 1.3f;

    [Header("Tham chiếu trong Prefab")]
    public Transform visionConeTransform;
    public GameObject alertIcon;
    public Transform visualTransform;

    private Transform playerTransform;
    private bool isEliminated;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerTransform = playerObj.transform;

    }

    private void Update()
    {
        if (!canBeEliminated || isEliminated || playerTransform == null) return;

        if (alertIcon != null && alertIcon.activeSelf) return;

        Vector2 toPlayer = (Vector2)playerTransform.position - (Vector2)transform.position;
        if (toPlayer.magnitude > takedownRange) return;

        Vector2 guardFacing = visionConeTransform != null
            ? (Vector2)visionConeTransform.up
            : (Vector2)transform.up;

        float dot = Vector2.Dot(guardFacing.normalized, toPlayer.normalized);
        if (dot < -0.35f && Input.GetKeyDown(takedownKey))
        {
            EliminateGuard();
        }
    }

    private void EliminateGuard()
    {
        isEliminated = true;

        GuardAI ai = GetComponent<GuardAI>();
        if (ai != null) ai.enabled = false;

        if (visionConeTransform != null)
            visionConeTransform.gameObject.SetActive(false);

        if (alertIcon != null)
            alertIcon.SetActive(false);

        foreach (Collider2D col in GetComponents<Collider2D>())
            col.enabled = false;

        gameObject.SetActive(false);
    }
}