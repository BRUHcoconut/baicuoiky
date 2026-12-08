using UnityEngine;

public class ExitHintTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.TriggerStep3_ExitHint();
        }
    }
}