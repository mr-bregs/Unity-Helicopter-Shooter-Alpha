using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("������")]
    public GameObject bulletPrefab;
    public float fireRate = 2f;
    private float nextFireTime;

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Time.time > nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;
        // ������� ���� ���� (isEnemyBullet ���������� ���������� ����)
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        // ����������, ��� ���� �����, ��� ��� ���������
        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null) b.isEnemyBullet = true;
    }
}
