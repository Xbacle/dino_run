using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Di chuyển & Tự hủy")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float leftBound = -12f;

    private void Update()
    {
        // Dịch chuyển sang trái mỗi frame; nhân Time.deltaTime để tốc độ đều nhau trên mọi máy
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Ra khỏi màn hình bên trái thì tự xóa để tránh tốn bộ nhớ
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
}
