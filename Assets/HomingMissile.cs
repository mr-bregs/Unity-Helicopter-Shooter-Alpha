using UnityEngine;

public class HomingMissile : MonoBehaviour
{
    public float speed = 5f;
    public float rotateSpeed = 250f;
    public int damage = 1;

    private Transform target;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;

        Destroy(gameObject, 5f); // Время жизни ракеты
    }

    void FixedUpdate()
    {
        if (target == null || rb == null) return;

        // Вычисляем направление к игроку
        Vector2 direction = (Vector2)target.position - rb.position;
        direction.Normalize();

        // Магия вращения: заставляем ракету плавно "смотреть" на игрока
        float rotateAmount = Vector3.Cross(direction, transform.up).z;
        rb.angularVelocity = -rotateAmount * rotateSpeed;

        // Двигаем ракету всегда вперед по ее носу
        rb.linearVelocity = transform.up * speed;
        // Если Unity старая и выдает ошибку на linearVelocity, замени на rb.velocity
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<Health>(out Health h)) h.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
