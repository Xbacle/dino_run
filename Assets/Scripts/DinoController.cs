using UnityEngine;

public class DinoController : MonoBehaviour
{
    [Header("Cài đặt nhảy & cúi")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float duckColliderHeightRatio = 0.55f;

    [Header("Âm thanh")]
    [SerializeField] private AudioClip jumpClip;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Animator animator;
    private AudioSource audioSource;
    private Vector2 normalColliderSize;
    private Vector2 normalColliderOffset;
    private bool isGrounded;
    private bool isDucking;

    private void Awake()
    {
        // Lấy các component gắn trên chính GameObject Dino
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (boxCollider != null)
        {
            normalColliderSize = boxCollider.size;
            normalColliderOffset = boxCollider.offset;
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        bool pressDuck = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);

        if (pressDuck)
        {
            if (isGrounded && !isDucking)
            {
                StartDuck();
            }
            else if (!isGrounded)
            {
                // Đang ở trên không mà bấm Xuống thì rơi nhanh xuống đất
                rb.velocity = new Vector2(rb.velocity.x, -jumpForce);
            }
        }
        else if (isDucking)
        {
            StopDuck();
        }

        // Nhấn Space hoặc mũi tên Lên khi đang chạm đất và không cúi thì nhảy
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded && !isDucking)
        {
            Jump();
        }

        if (animator != null)
        {
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsDucking", isDucking);
        }
    }

    private void StartDuck()
    {
        isDucking = true;
        if (boxCollider != null)
        {
            float newHeight = normalColliderSize.y * duckColliderHeightRatio;
            float offsetShift = (normalColliderSize.y - newHeight) * 0.5f;
            boxCollider.size = new Vector2(normalColliderSize.x, newHeight);
            boxCollider.offset = new Vector2(normalColliderOffset.x, normalColliderOffset.y - offsetShift);
        }
    }

    private void StopDuck()
    {
        isDucking = false;
        if (boxCollider != null)
        {
            boxCollider.size = normalColliderSize;
            boxCollider.offset = normalColliderOffset;
        }
    }

    private void Jump()
    {
        isGrounded = false;
        // Đặt vận tốc theo trục Y để nhảy lên dứt khoát
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);

        if (audioSource != null && jumpClip != null)
        {
            audioSource.PlayOneShot(jumpClip);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Khi chạm vào object có Tag là "Ground" thì cho phép nhảy tiếp
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Khi đi vào vùng Trigger có Tag "Obstacle" thì thua
        if (other.CompareTag("Obstacle"))
        {
            if (animator != null)
            {
                animator.SetTrigger("Dead");
            }
            GameManager.Instance.GameOver();
        }
    }
}
