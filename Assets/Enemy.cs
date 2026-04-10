using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float flySpeed = 3f;
    public int scoreValue = 1;
    
    [Header("Лут")]
    public bool useLootSystem = true; // использовать новую систему лута?
    // Если useLootSystem = false, используется старая система (если есть)

    void Update()
    {
        if (Time.timeScale == 0) return;

        float totalSpeed = (3f * GameManager.GameSpeed) + flySpeed;
        transform.Translate(Vector3.down * totalSpeed * Time.deltaTime, Space.World);

        if (transform.position.y < -10f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<Health>(out Health playerHealth))
                playerHealth.TakeDamage(1);

            Die();
        }
    }
    
    // Вызывается при смерти (из пули или столкновения)
    public void Die()
    {
        // Добавляем очки
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null) gm.AddScore(scoreValue);
        
        // Пробуем выпасть лут через LootSystem
        if (useLootSystem)
        {
            LootSystem lootSystem = Object.FindFirstObjectByType<LootSystem>();
            if (lootSystem != null)
            {
                lootSystem.TryDropLoot(transform.position);
            }
        }
        
        Destroy(gameObject);
    }
}
