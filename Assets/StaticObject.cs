using UnityEngine;

public class Turret : MonoBehaviour
{
    private float worldScrollSpeed = 3f;

    void Start()
    {
        // ���� �������� �� ����������, ���� �� ����� - ����� 3
        WorldGenerator wg = Object.FindFirstObjectByType<WorldGenerator>();
        if (wg != null) worldScrollSpeed = wg.scrollSpeed;

        // ���� ���� ����
        if (TryGetComponent<SpriteRenderer>(out SpriteRenderer sr)) sr.sortingOrder = 5;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        // �������� ��������� � �����
        float currentMovement = worldScrollSpeed * GameManager.GameSpeed;
        transform.position += Vector3.down * currentMovement * Time.deltaTime;

        if (transform.position.y < -15f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<Health>(out Health hp)) hp.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
