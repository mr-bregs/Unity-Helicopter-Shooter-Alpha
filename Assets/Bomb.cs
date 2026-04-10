using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Настройки")]
    public float throwDistance = 2f; // дальность броска
    public float throwHeight = 1.5f; // высота дуги
    public float throwDuration = 0.8f; // время полёта
    public int damage = 5;
    public float explosionRadius = 2f;
    public GameObject explosionEffect;
    
    [HideInInspector]
    public Vector3 moveDirection = Vector3.right; // направление броска (влево/вправо)
    
    private Vector3 startPos;
    private Vector3 targetPos;
    private float startTime;
    private bool isLanded = false;
    
    void Start()
    {
        startPos = transform.position;
        // Целевая точка - вбок и немного вниз от игрока
        targetPos = startPos + new Vector3(moveDirection.x * throwDistance, -1f, 0);
        startTime = Time.time;
        
        Debug.Log("Бомба брошена с " + startPos + " до " + targetPos);
    }
    
    void Update()
    {
        if (Time.timeScale == 0 || isLanded) return;
        
        float elapsed = Time.time - startTime;
        float t = elapsed / throwDuration;
        
        if (t >= 1f)
        {
            // Бомба приземлилась
            transform.position = targetPos;
            Explode();
            return;
        }
        
        // Движение по дуге (парабола)
        // Горизонтальное движение - линейное
        Vector3 horizontalPos = Vector3.Lerp(startPos, targetPos, t);
        // Вертикальное смещение - парабола (взлёт и падение)
        float heightOffset = Mathf.Sin(t * Mathf.PI) * throwHeight;
        
        transform.position = new Vector3(horizontalPos.x, horizontalPos.y + heightOffset, horizontalPos.z);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Взрываемся при столкновении с наземной целью
        if (other.GetComponent<GroundTarget>() != null)
        {
            Explode();
        }
    }
    
    void Explode()
    {
        if (isLanded) return; // уже взорвалась
        isLanded = true;
        
        // Эффект взрыва
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        
        // Урон по области
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            GroundTarget target = hit.GetComponent<GroundTarget>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
        
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
