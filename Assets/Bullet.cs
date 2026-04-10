using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;
    public bool isEnemyBullet = false; // ������ ������� �� ������� ���� �����

    void Update()
    {
        if (Time.timeScale == 0) return;

        // пули врагов летят вниз, пули игрока летят в направлении поворота (для тройного выстрела)
        if (isEnemyBullet)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
        }
        else
        {
            // пули игрока летят в направлении своего поворота (вверх относительно спрайта)
            transform.Translate(Vector3.up * speed * Time.deltaTime, Space.Self);
        }

        // удаление за пределами экрана
        if (transform.position.y > 20f || transform.position.y < -20f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth == null) return;

        if (isEnemyBullet)
        {
            if (other.CompareTag("Player"))
            {
                targetHealth.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        else
        {
            // ���� ������: ���� ����, ����� ������
            if (!other.CompareTag("Player"))
            {
                targetHealth.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
