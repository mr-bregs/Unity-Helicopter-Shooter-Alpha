using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public int damage = 1;

    void Update()
    {
        if (Time.timeScale == 0) return;
        // пуля врага летит вниз в мировых координатах
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        if (transform.position.y < -10f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ���� ��������� ������� � ����� Player
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject); // ���� ��������
        }
    }
}
