using UnityEngine;

[DefaultExecutionOrder(10)]
public class SimpleWalkAnimator : MonoBehaviour
{
    [Header("Sprites (4 khung nhịp chạy chuẩn)")]
    public Sprite idleSprite;
    public Sprite walkSprite1;
    public Sprite walkPassSprite;
    public Sprite walkSprite2;

    [Header("Tốc độ & Độ nhún")]
    public float frameInterval = 0.18f;
    public float bobHeight = 0f;
    public float stepTilt = 0f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D parentRb;
    private Vector3 lastParentPos;
    private Vector3 baseLocalPos;
    private float frameTimer;
    private float stopTimer = 1f;
    private int frameIndex;
    private bool isMoving;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseLocalPos = transform.localPosition;
        if (transform.parent != null)
        {
            parentRb = transform.parent.GetComponent<Rigidbody2D>();
            lastParentPos = transform.parent.position;
        }
    }

    private void Start()
    {
        if (transform.parent != null)
            lastParentPos = transform.parent.position;

        stopTimer = 1f;
        isMoving = false;
        if (idleSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = idleSprite;
    }

    private void Update()
    {
        if (transform.parent == null || spriteRenderer == null || Time.deltaTime <= 0f) return;

        float speed = parentRb != null
            ? parentRb.linearVelocity.magnitude
            : Vector2.Distance(transform.parent.position, lastParentPos) / Time.deltaTime;

        lastParentPos = transform.parent.position;

        if (speed > 0.15f)
            stopTimer = 0f;
        else
            stopTimer += Time.deltaTime;

        isMoving = stopTimer < 0.08f;

        if (isMoving)
        {
            frameTimer += Time.deltaTime;
            if (frameTimer >= frameInterval)
            {
                frameTimer = 0f;
                frameIndex = (frameIndex + 1) % 4;
            }

            Sprite passFrame = walkPassSprite != null ? walkPassSprite : walkSprite1;
            Sprite secondStride = walkSprite2 != null ? walkSprite2 : walkSprite1;

            switch (frameIndex)
            {
                case 0: spriteRenderer.sprite = walkSprite1; break;
                case 1: spriteRenderer.sprite = passFrame; break;
                case 2: spriteRenderer.sprite = secondStride; break;
                case 3: spriteRenderer.sprite = passFrame; break;
            }

            if (bobHeight > 0f)
            {
                float phase = (frameTimer / frameInterval) * Mathf.PI;
                float bobOffset = Mathf.Abs(Mathf.Sin(phase)) * bobHeight;
                transform.localPosition = new Vector3(baseLocalPos.x, baseLocalPos.y + bobOffset, baseLocalPos.z);
            }
            else
            {
                transform.localPosition = baseLocalPos;
            }
        }
        else
        {
            frameTimer = 0f;
            frameIndex = 0;
            if (idleSprite != null) spriteRenderer.sprite = idleSprite;
            transform.localPosition = baseLocalPos;
        }
    }

    private void LateUpdate()
    {
        if (isMoving && stepTilt > 0f)
        {
            float dir = (frameIndex == 0 || frameIndex == 1) ? 1f : -1f;
            transform.rotation = Quaternion.Euler(0f, 0f, dir * stepTilt);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }
    }
}