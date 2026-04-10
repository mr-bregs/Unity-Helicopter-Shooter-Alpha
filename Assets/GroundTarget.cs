using UnityEngine;

public class GroundTarget : MonoBehaviour
{
    [Header("Настройки")]
    public int health = 3;
    public int scoreValue = 5;
    public GameObject explosionEffect;
    
    [Header("Движение")]
    public bool moveSideways = true; // true = движется сбоку, false = стоит на месте (как турель)
    public float sidewaysSpeed = 2f; // скорость движения вбок
    public float slowWorldFactor = 0.3f; // во сколько раз замедляется мир (0.3 = 30% от обычной скорости)
    
    [Header("Лут")]
    public bool useLootSystem = true; // использовать глобальную систему лута?
    // Старая система (если LootSystem не найден)
    public GameObject[] lootPrefabs;
    public float dropChance = 30f;
    
    [Header("Стрельба (пока не активно)")]
    public bool canShoot = false;
    // public bool useHoming = false; // самонаводящиеся
    // public bool useDirectShot = false; // прямой выстрел
    
    private bool isDead = false;
    private bool isActive = false; // активен ли танк (влияет на замедление мира)
    private float direction = 1f; // 1 = вправо, -1 = влево
    
    void Start()
    {
        Debug.Log("Танк создан на позиции: " + transform.position);
        
        if (moveSideways)
        {
            // Сохраняем оригинальный размер
            Vector3 originalScale = transform.localScale;
            
            // Выбираем сторону появления (лево или право)
            float startX = Random.value > 0.5f ? -8f : 8f;
            direction = startX < 0 ? 1f : -1f; // движемся к центру
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
            
            // Поворачиваем танк в направлении движения (сохраняя оригинальный размер)
            transform.localScale = new Vector3(originalScale.x * direction, originalScale.y, originalScale.z);
            
            isActive = true;
            // Замедляем мир
            SlowWorld(true);
        }
    }
    
    void Update()
    {
        if (Time.timeScale == 0) return;
        
        if (moveSideways && isActive)
        {
            // Движение вбок
            transform.Translate(Vector3.right * direction * sidewaysSpeed * Time.deltaTime);
            
            // Небольшое движение вниз вместе с миром (замедленное)
            float worldMovement = 3f * GameManager.GameSpeed * Time.deltaTime * slowWorldFactor;
            transform.Translate(Vector3.down * worldMovement);
            
            // Проверка выхода за экран
            if (Mathf.Abs(transform.position.x) > 10f || transform.position.y < -10f)
            {
                // Танк ушёл за экран - восстанавливаем скорость мира
                SlowWorld(false);
                Destroy(gameObject);
            }
        }
        else
        {
            // Обычное движение вниз (для статичных целей)
            float currentMovement = 3f * GameManager.GameSpeed * Time.deltaTime;
            transform.Translate(Vector3.down * currentMovement);
            
            if (transform.position.y < -10f) Destroy(gameObject);
        }
    }
    
    void SlowWorld(bool slow)
    {
        if (slow)
        {
            Debug.Log("Мир замедлен! Танк активен.");
            GameManager.worldSpeedMultiplier = slowWorldFactor;
        }
        else
        {
            Debug.Log("Мир восстановлен! Танк ушёл.");
            GameManager.worldSpeedMultiplier = 1f;
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        
        health -= damage;
        
        // Эффект попадания
        if (health > 0)
        {
            // Можно добавить анимацию повреждения
            FlashDamage();
        }
        else
        {
            Die();
        }
    }
    
    void FlashDamage()
    {
        // Простой эффект мигания при повреждении
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color original = sr.color;
            sr.color = Color.red;
            Invoke("RestoreColor", 0.1f);
        }
    }
    
    void RestoreColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;
    }
    
    void Die()
    {
        isDead = true;
        
        // Восстанавливаем скорость мира если танк был активен
        if (isActive)
        {
            SlowWorld(false);
        }
        
        // Эффект взрыва
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        
        // Добавление очков
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null) gm.AddScore(scoreValue);
        
        // Выпадение лута
        if (useLootSystem)
        {
            LootSystem lootSystem = Object.FindFirstObjectByType<LootSystem>();
            if (lootSystem != null)
            {
                lootSystem.TryDropLoot(transform.position);
            }
            else if (lootPrefabs != null && lootPrefabs.Length > 0 && Random.Range(0f, 100f) <= dropChance)
            {
                Instantiate(lootPrefabs[Random.Range(0, lootPrefabs.Length)], transform.position, Quaternion.identity);
            }
        }
        else if (lootPrefabs != null && lootPrefabs.Length > 0 && Random.Range(0f, 100f) <= dropChance)
        {
            Instantiate(lootPrefabs[Random.Range(0, lootPrefabs.Length)], transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Танки убиваются ТОЛЬКО бомбами, не пулями!
        if (other.CompareTag("Bomb"))
        {
            Bomb bomb = other.GetComponent<Bomb>();
            if (bomb != null)
            {
                TakeDamage(bomb.damage);
            }
        }
    }
}
