using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [Header("������� ������")]
    public float xLimit = 6.4f;
    public float yMin = -4.5f;
    public float yMax = 4.5f;

    [Header("������")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.15f;
    private float nextFireTime;

    [Header("�������� (Power-Up)")]
    public bool isPowerUpActive = false;
    public float powerUpDuration = 10f;
    
    [Header("�����")]
    public GameObject bombPrefab;
    public float bombCooldown = 2f;
    private float nextBombTime;

    [Header("��������� ��������")]
    public float smoothSpeed = 5f;
    public float tiltAmount = 20f;
    public float tiltSmoothness = 5f;

    private Vector3 targetPosition;
    private float currentTiltZ;

    void Update()
    {
        if (Time.timeScale == 0) return;

        HandleMovement();
        HandleTilt();

        if (Mouse.current.leftButton.isPressed && Time.time > nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
        
        // Сброс бомбы по правой кнопке мыши (Input.GetMouseButtonDown для надежности)
        if (Input.GetMouseButtonDown(1) && Time.time > nextBombTime && bombPrefab != null)
        {
            DropBomb();
            nextBombTime = Time.time + bombCooldown;
        }
    }

    void HandleMovement()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));

        targetPosition = new Vector3(
            Mathf.Clamp(worldPos.x, -xLimit, xLimit),
            Mathf.Clamp(worldPos.y, yMin, yMax),
            0
        );

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
    }

    void HandleTilt()
    {
        float moveDeltaX = targetPosition.x - transform.position.x;
        float targetTilt = -moveDeltaX * tiltAmount;
        currentTiltZ = Mathf.Lerp(currentTiltZ, Mathf.Clamp(targetTilt, -tiltAmount, tiltAmount), Time.deltaTime * tiltSmoothness);
        transform.rotation = Quaternion.Euler(0, 0, currentTiltZ);
    }

    void Shoot()
    {
        if (!bulletPrefab) return;

        // позиция спавна пули - firePoint или позиция игрока
        Vector3 spawnPos = firePoint ? firePoint.position : transform.position;
        
        // базовый поворот - всегда вверх (без наклона игрока)
        Quaternion baseRotation = Quaternion.identity;

        if (isPowerUpActive)
        {
            // тройной выстрел
            Instantiate(bulletPrefab, spawnPos, baseRotation);
            Instantiate(bulletPrefab, spawnPos, baseRotation * Quaternion.Euler(0, 0, 20f));
            Instantiate(bulletPrefab, spawnPos, baseRotation * Quaternion.Euler(0, 0, -20f));
        }
        else
        {
            Instantiate(bulletPrefab, spawnPos, baseRotation);
        }
    }

    // ����� ��� ������ CS1061 � Item.cs
    public void ActivatePowerUp()
    {
        isPowerUpActive = true;
        CancelInvoke("DeactivatePowerUp");
        Invoke("DeactivatePowerUp", powerUpDuration);
    }

    void DeactivatePowerUp() => isPowerUpActive = false;
    
    void DropBomb()
    {
        // Создаём две бомбы - влево и вправо от Player
        Vector3 leftPos = new Vector3(transform.position.x - 0.3f, transform.position.y - 0.2f, transform.position.z);
        Vector3 rightPos = new Vector3(transform.position.x + 0.3f, transform.position.y - 0.2f, transform.position.z);
        
        // Направления: вниз-влево и вниз-вправо (под углом)
        Vector3 leftDir = new Vector3(-0.5f, -1f, 0).normalized; // вниз-влево
        Vector3 rightDir = new Vector3(0.5f, -1f, 0).normalized; // вниз-вправо
        
        if (bombPrefab != null)
        {
            // Используем префаб если назначен
            GameObject bombLeft = Instantiate(bombPrefab, leftPos, Quaternion.identity);
            GameObject bombRight = Instantiate(bombPrefab, rightPos, Quaternion.identity);
            
            // Настраиваем направление полёта
            SetBombDirection(bombLeft, leftDir);
            SetBombDirection(bombRight, rightDir);
            
            Debug.Log("Две бомбы сброшены (префаб)");
        }
        else
        {
            // Создаём бомбы программно
            CreateBombManually(leftPos, leftDir);
            CreateBombManually(rightPos, rightDir);
        }
    }
    
    void SetBombDirection(GameObject bomb, Vector3 direction)
    {
        Bomb bombScript = bomb.GetComponent<Bomb>();
        if (bombScript != null)
        {
            bombScript.moveDirection = direction;
        }
    }
    
    void CreateBombManually(Vector3 position, Vector3 direction)
    {
        GameObject bomb = new GameObject("Bomb");
        bomb.transform.position = position;
        bomb.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        bomb.tag = "Bomb"; // ВАЖНО: тег для распознавания
        
        // Добавляем SpriteRenderer с кругом
        SpriteRenderer sr = bomb.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircleSprite();
        sr.color = Color.black; // чёрная бомба
        sr.sortingOrder = 10;
        
        // Добавляем Rigidbody2D (кинематический - для триггеров)
        Rigidbody2D rb = bomb.AddComponent<Rigidbody2D>();
        rb.isKinematic = true;
        rb.gravityScale = 0;
        
        // Добавляем CircleCollider2D
        CircleCollider2D col = bomb.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;
        
        // Добавляем Bomb скрипт
        Bomb bombScript = bomb.AddComponent<Bomb>();
        bombScript.damage = 5;
        bombScript.explosionRadius = 2f;
        bombScript.moveDirection = direction; // направление броска
        
        Debug.Log("Бомба создана вручную на позиции: " + position + " направление: " + direction);
    }
    
    Sprite GetCircleSprite()
    {
        // Создаём простой круг программно
        Texture2D tex = new Texture2D(64, 64);
        Color[] colors = new Color[64 * 64];
        Vector2 center = new Vector2(32, 32);
        float radius = 30f;
        
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                colors[y * 64 + x] = (dist <= radius) ? Color.white : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64);
        return sprite;
    }
}
