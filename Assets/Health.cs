using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    public bool isPlayer = false;
    private bool isDead = false;

    [Header("���")]
    public GameObject[] lootPrefabs;
    public float dropChance = 20f;

    private GameManager gm;

    void Start()
    {
        currentHealth = maxHealth;
        gm = Object.FindFirstObjectByType<GameManager>();
        if (isPlayer && gm != null) gm.UpdateHealth(currentHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (isPlayer && gm != null) gm.UpdateHealth(currentHealth);

        if (currentHealth <= 0)
        {
            isDead = true;
            Die();
        }
    }

    // ��� ���� ����� ����� ��� ������ � Item.cs
    public void AddHealth(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        if (isPlayer && gm != null) gm.UpdateHealth(currentHealth);
    }

    void Die()
    {
        // ���������, ���� �� �� ������� ������ ������, � �������� ��� ��������
        ExplosiveBarrel barrel = GetComponent<ExplosiveBarrel>();
        if (barrel != null)
        {
            barrel.Explode();
        }

        if (isPlayer)
        {
            if (gm != null) gm.RestartGame();
        }
        else
        {
            // Пробуем новую систему лута
            LootSystem lootSystem = Object.FindFirstObjectByType<LootSystem>();
            if (lootSystem != null)
            {
                lootSystem.TryDropLoot(transform.position);
            }
            // Если LootSystem нет - используем старую систему
            else if (lootPrefabs != null && lootPrefabs.Length > 0 && Random.Range(0f, 100f) <= dropChance)
            {
                Instantiate(lootPrefabs[Random.Range(0, lootPrefabs.Length)], transform.position, Quaternion.identity);
            }

            if (gm != null) gm.AddScore(1);
            Destroy(gameObject);
        }
    }
}
