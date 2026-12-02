using UnityEngine;

public class DinoController : MonoBehaviour
{
    [Header("Cài đặt nhảy & cúi")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private Vector3 duckScale = new Vector3(1.2f, 0.75f, 1f);

    private Rigidbody2D rb;
    private Vector3 normalScale;
    private bool isGrounded;
    private bool isDucking;

    private void Awake()
    {
        // Lấy component Rigidbody2D gắn trên chính GameObject Dino
        rb = GetComponent<Rigidbody2D>();
        normalScale = transform.localScale;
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
    }

    private void StartDuck()
    {
        isDucking = true;
        transform.localScale = duckScale;
    }

    private void StopDuck()
    {
        isDucking = false;
        // Nâng nhẹ vị trí lên để chân không bị lún vào đất khi đứng thẳng lại
        float heightDiff = (normalScale.y - duckScale.y) * 0.5f;
        transform.position += Vector3.up * heightDiff;
        transform.localScale = normalScale;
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
