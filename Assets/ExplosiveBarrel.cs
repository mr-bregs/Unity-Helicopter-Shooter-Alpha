using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    public float explosionRadius = 2.5f;
    public int explosionDamage = 2;
    private bool hasExploded = false;

    private void OnDestroy()
    {
        // Взрываемся только если игра запущена и еще не взрывались
        if (!hasExploded && Application.isPlaying)
        {
            Explode();
        }
    }

    public void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D obj in objectsInRange)
        {
            if (obj.gameObject == gameObject) continue;

            Health h = obj.GetComponent<Health>();
            if (h != null)
            {
                h.TakeDamage(explosionDamage);
            }
        }
    }
}
