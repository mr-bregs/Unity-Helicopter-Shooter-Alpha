using UnityEngine;

public class Boss : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float sideLimit = 5f;
    private bool movingRight = true;
    private bool introDone = false;

    public GameObject simpleBulletPrefab;
    public float simpleFireRate = 1.2f;
    private float nextSimpleFire;

    public GameObject homingMissilePrefab;
    public float missileRate = 4f;
    private float nextMissileFire;

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (!introDone)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(0, 3f, 0), Time.deltaTime * 1.5f);
            if (Vector3.Distance(transform.position, new Vector3(0, 3f, 0)) < 0.1f) introDone = true;
            return;
        }

        // �������� �����-������
        float direction = movingRight ? 1f : -1f;
        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;
        if (transform.position.x >= sideLimit) movingRight = false;
        if (transform.position.x <= -sideLimit) movingRight = true;

        // ��������
        if (Time.time > nextSimpleFire && simpleBulletPrefab != null)
        {
            // ������� ���� ���� � ���� (isEnemyBullet ���������� ����������)
            GameObject bullet = Instantiate(simpleBulletPrefab, transform.position, Quaternion.identity);

            // ����� �������� � ��� ���������
            if (bullet.TryGetComponent<Bullet>(out Bullet b)) b.isEnemyBullet = true;

            nextSimpleFire = Time.time + simpleFireRate;
        }

        // стрельба самонаводящимися ракетами
        if (Time.time > nextMissileFire && homingMissilePrefab != null)
        {
            // поворачиваем ракету вниз (180 градусов) чтобы она летела к игроку
            Instantiate(homingMissilePrefab, transform.position, Quaternion.Euler(0, 0, 180f));
            nextMissileFire = Time.time + missileRate;
        }
    }

    private void OnDestroy()
    {
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null) gm.EndBossFight();
    }
}
