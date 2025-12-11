using UnityEngine;

public class PlayerUpgrade : MonoBehaviour
{
    public PlayerShoot shooter;        // PlayerShoot reference
    public PlayerMovement movement;    // PlayerMovement reference

    // Upgrade Bullet Damage
    public void UpgradeDamage()
    {
        shooter.bulletDamage++;
        Debug.Log("Damage upgraded: " + shooter.bulletDamage);
    }

    // Upgrade Fire Rate (lower fireRate = shoots faster)
    public void UpgradeFireRate()
    {
        shooter.fireRate *= 0.85f;     // 15% faster
        Debug.Log("Fire rate upgraded: " + shooter.fireRate);
    }

    // Upgrade Player Speed
    public void UpgradeSpeed()
    {
        movement.speed += 1f;          // add to movement speed
        Debug.Log("Speed upgraded: " + movement.speed);
    }

    // Heal Player
    public void HealPlayer()
    {
        Health health = GetComponent<Health>();
        if (health != null)
        {
            health.Heal(1);
            Debug.Log("Player healed 1 HP. Current: " + health.currentHealth);
        }
    }
}
