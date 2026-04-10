using UnityEngine;

[System.Serializable]
public class LootItem
{
    public GameObject prefab;
    [Range(0f, 100f)]
    public float dropChance = 10f;
    [Tooltip("Минимальный счёт для выпадения этого лута")]
    public int minScoreRequired = 0;
}

public class LootSystem : MonoBehaviour
{
    [Header("Настройки лута")]
    public LootItem[] possibleLoot; // Все возможные предметы лута
    
    [Header("Базовый шанс выпадения")]
    [Range(0f, 100f)]
    public float baseDropChance = 15f; // Базовый шанс что вообще выпадет лут
    
    [Header("Модификаторы сложности")]
    public bool scaleWithScore = true; // Увеличивать шанс с счётом?
    public float chanceIncreasePerScore = 0.001f; // На сколько % увеличивается шанс за очко
    
    // Вызывается при смерти объекта
    public void TryDropLoot(Vector3 position)
    {
        // Проверяем базовый шанс выпадения
        float currentChance = GetCurrentDropChance();
        if (Random.Range(0f, 100f) > currentChance)
        {
            return; // Лут не выпал
        }
        
        // Выбираем какой именно лут выпадет
        GameObject lootPrefab = SelectLootItem();
        if (lootPrefab != null)
        {
            Instantiate(lootPrefab, position, Quaternion.identity);
            Debug.Log("Выпал лут: " + lootPrefab.name + " на позиции " + position);
        }
    }
    
    float GetCurrentDropChance()
    {
        float chance = baseDropChance;
        
        if (scaleWithScore)
        {
            // Получаем текущий счёт
            GameManager gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                int score = gm.GetScore();
                chance += score * chanceIncreasePerScore;
            }
        }
        
        return Mathf.Clamp(chance, 0f, 100f);
    }
    
    GameObject SelectLootItem()
    {
        if (possibleLoot == null || possibleLoot.Length == 0) return null;
        
        // Фильтруем лут по минимальному счёту
        System.Collections.Generic.List<LootItem> availableLoot = new System.Collections.Generic.List<LootItem>();
        int currentScore = 0;
        
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null) currentScore = gm.GetScore();
        
        foreach (var item in possibleLoot)
        {
            if (item.prefab != null && currentScore >= item.minScoreRequired)
            {
                availableLoot.Add(item);
            }
        }
        
        if (availableLoot.Count == 0) return null;
        
        // Случайный выбор с учётом шансов
        float totalWeight = 0f;
        foreach (var item in availableLoot)
        {
            totalWeight += item.dropChance;
        }
        
        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;
        
        foreach (var item in availableLoot)
        {
            currentWeight += item.dropChance;
            if (randomValue <= currentWeight)
            {
                return item.prefab;
            }
        }
        
        return availableLoot[availableLoot.Count - 1].prefab;
    }
}
