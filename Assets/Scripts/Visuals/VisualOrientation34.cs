using UnityEngine;

public class VisualOrientation34 : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Vector3 lastParentPos;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (transform.parent != null)
            lastParentPos = transform.parent.position;
    }

    private void LateUpdate()
    {
        transform.rotation = Quaternion.identity;

        if (transform.parent == null || spriteRenderer == null) return;

        float deltaX = transform.parent.position.x - lastParentPos.x;
        if (Mathf.Abs(deltaX) > 0.001f)
        {
            spriteRenderer.flipX = deltaX < 0f;
        }

        lastParentPos = transform.parent.position;
    }
}