using UnityEngine;

public class DinoController : MonoBehaviour
{
    [Header("Cài đặt nhảy")]
    [SerializeField] private float jumpForce = 15f;

    private Rigidbody2D rb;
    private bool isGrounded;

    private void Awake()
    {
        // Lấy component Rigidbody2D gắn trên chính GameObject Dino
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        // Nhấn Space hoặc mũi tên Lên khi đang chạm đất thì nhảy
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            Jump();
        }
    }

    private void Jump()
    {
        isGrounded = false;
        // Đặt vận tốc theo trục Y để nhảy lên dứt khoát
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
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
            GameManager.Instance.GameOver();
        }
    }
}
