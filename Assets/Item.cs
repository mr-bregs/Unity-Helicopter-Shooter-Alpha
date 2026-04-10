using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType { Health, PowerUp }
    public ItemType type; // � ���������� ������ Health

    void Update()
    {
        if (Time.timeScale == 0) return;

        // Лут движется вниз вместе с игровым миром
        float currentMovement = 3f * GameManager.GameSpeed * Time.deltaTime;
        transform.Translate(Vector3.down * currentMovement);

        // ���� ������ �� ����� � �������
        if (transform.position.y < -6f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            PlayerControl playerMove = other.GetComponent<PlayerControl>();

            if (type == ItemType.Health && playerHealth != null)
            {
                playerHealth.AddHealth(1);
            }
            else if (type == ItemType.PowerUp && playerMove != null)
            {
                playerMove.ActivatePowerUp(); // �������� ��������� ��������
            }

            Destroy(gameObject);
        }
    }

}
