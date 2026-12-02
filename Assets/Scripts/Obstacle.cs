using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Di chuyển & Tự hủy")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float leftBound = -12f;

    private void Update()
    {
        float currentSpeed = GameManager.Instance != null ? GameManager.Instance.GameSpeed : moveSpeed;

        // Dịch chuyển sang trái mỗi frame theo tốc độ chung của GameManager
        transform.position += Vector3.left * currentSpeed * Time.deltaTime;

        // Ra khỏi màn hình bên trái thì tự xóa để tránh tốn bộ nhớ
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
}
