using UnityEngine;

public class Bullet : MonoBehaviour
{
    public string shooterTag;   // "Player" or "Enemy"
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Do not collide with own shooter
        if (other.CompareTag(shooterTag))
            return;

        // --- PLAYER BULLET HITS ENEMY ---
        if (shooterTag == "Player" && other.CompareTag("Enemy"))
        {
            // Damage enemy
            other.GetComponent<Health>()?.TakeDamage(damage);

            // Flash effect
            other.GetComponent<HitFlash>()?.Flash();

            // Play enemy hit sound
            SoundManager.instance.PlaySound(SoundManager.instance.enemyHit);

            Destroy(gameObject);
        }

        // --- ENEMY BULLET HITS PLAYER ---
        if (shooterTag == "Enemy" && other.CompareTag("Player"))
        {
            // Damage player
            other.GetComponent<Health>()?.TakeDamage(damage);

            // Flash effect
            other.GetComponent<HitFlash>()?.Flash();

            // Play player hurt sound
            SoundManager.instance.PlaySound(SoundManager.instance.playerHit);

            Destroy(gameObject);
        }
    }

    void Start()
    {
        Destroy(gameObject, 3f);
    }
}
