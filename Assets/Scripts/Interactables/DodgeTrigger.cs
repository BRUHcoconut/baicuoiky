using UnityEngine;

public class DodgeTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance?.TriggerStep2_Dodge();
    }
}
