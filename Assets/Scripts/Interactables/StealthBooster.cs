using System.Collections;
using UnityEngine;

public class StealthBooster : MonoBehaviour
{
    public enum BoosterType { SilentSurge, EmpCell }

    [Header("Cấu hình Booster")]
    public BoosterType boosterType = BoosterType.SilentSurge;
    public float duration = 4f;

    [Header("Silent Surge (Tăng tốc & Triệt tiếng động)")]
    public float speedMultiplier = 1.35f;

    [Header("EMP Cell (Vô hiệu hóa Camera & Drone)")]
    public float empRadius = 4.5f;
    public LayerMask securityLayer;

    public static bool IsSilentActive { get; private set; }

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || !other.CompareTag("Player")) return;
        isCollected = true;

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        if (boosterType == BoosterType.SilentSurge)
            StartCoroutine(ActivateSilentSurge(other.gameObject));
        else
            StartCoroutine(ActivateEmpPulse());
    }

    private IEnumerator ActivateSilentSurge(GameObject player)
    {
        IsSilentActive = true;
        PlayerController controller = player.GetComponent<PlayerController>();
        float originalSpeed = 0f;

        if (controller != null)
        {
            originalSpeed = controller.moveSpeed;
            controller.moveSpeed *= speedMultiplier;
        }

        yield return new WaitForSeconds(duration);

        if (controller != null)
            controller.moveSpeed = originalSpeed;

        IsSilentActive = false;
        Destroy(gameObject);
    }

    private IEnumerator ActivateEmpPulse()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, empRadius, securityLayer);
        foreach (var target in targets)
        {
            target.enabled = false;
        }

        yield return new WaitForSeconds(duration);

        foreach (var target in targets)
        {
            if (target != null) target.enabled = true;
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (boosterType == BoosterType.EmpCell)
        {
            Gizmos.color = new Color(0.98f, 0.75f, 0.14f, 0.4f);
            Gizmos.DrawWireSphere(transform.position, empRadius);
        }
    }
}