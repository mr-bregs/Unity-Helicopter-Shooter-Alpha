using UnityEngine;
using System.Collections.Generic;

public class WorldGenerator : MonoBehaviour
{
    [Header("Настройки фона")]
    public GameObject[] tilePrefabs;
    public float stepY = 10f;
    public float scrollSpeed = 3f;

    [Header("Настройки спавна")]
    public int startTilesCount = 6;
    
    [Header("Наземные цели")]
    public GameObject[] groundTargets; // танки, машины, здания
    public float groundTargetSpawnChance = 0.3f; // 30% шанс спавна цели на тайле
    public float groundTargetY = -3f; // Y позиция для наземных целей

    private List<GameObject> activeTiles = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < startTilesCount; i++)
        {
            SpawnTile(i * stepY);
        }
    }

    void Update()
    {
        float currentMovement = scrollSpeed * GameManager.GameSpeed * Time.deltaTime;

        for (int i = 0; i < activeTiles.Count; i++)
        {
            if (activeTiles[i] != null)
                activeTiles[i].transform.Translate(Vector3.down * currentMovement);
        }

        // Удаление ушедших тайлов и спавн новых
        if (activeTiles.Count > 0 && activeTiles[0] != null && activeTiles[0].transform.position.y < -15f)
        {
            GameObject tileToRemove = activeTiles[0];
            activeTiles.RemoveAt(0);
            Destroy(tileToRemove);

            if (activeTiles.Count > 0 && activeTiles[activeTiles.Count - 1] != null)
            {
                float lastY = activeTiles[activeTiles.Count - 1].transform.position.y;
                SpawnTile(lastY + stepY);
            }
        }
    }

    void SpawnTile(float yPos)
    {
        if (tilePrefabs == null || tilePrefabs.Length == 0) return;
        
        // Спавним фоновый тайл
        GameObject prefab = tilePrefabs[Random.Range(0, tilePrefabs.Length)];
        GameObject newTile = Instantiate(prefab, new Vector3(0, yPos, 0), Quaternion.identity);
        activeTiles.Add(newTile);
        
        // Спавним наземную цель (танк) с шансом - на уровне игрока
        if (groundTargets != null && groundTargets.Length > 0 && Random.value < groundTargetSpawnChance)
        {
            GameObject targetPrefab = groundTargets[Random.Range(0, groundTargets.Length)];
            // Танк спавнится на уровне игрока (Y = 0) или немного выше
            float tankY = Random.Range(-1f, 2f);
            Vector3 targetPos = new Vector3(0, tankY, 0); // X будет установлен в GroundTarget.Start()
            Instantiate(targetPrefab, targetPos, Quaternion.identity);
        }
    }
}
