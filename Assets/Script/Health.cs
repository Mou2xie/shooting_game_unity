using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;

    [SerializeField] private HealthBar healthBar;
    [SerializeField] private string gameOverSceneName = "GameOver";

    void Start()
    {
        currentHealth = maxHealth;

        // Auto-create health bar if missing
        if (healthBar == null)
        {
            healthBar = HealthBar.Create(transform);
        }

        // Initialize bar if assigned
        if (healthBar != null)
        {
            healthBar.Attach(transform);
            healthBar.SetValue(1f);
        }
    }

    public void TakeDamage(int dmg)
    {
        currentHealth -= dmg;

        float percent = (float)currentHealth / maxHealth;

        if (healthBar != null)
            healthBar.SetValue(percent);

        // PLAY DAMAGE SOUND
        if (CompareTag("Player"))
        {
            SoundManager.instance?.PlaySound(SoundManager.instance.playerHit);
        }
        else if (CompareTag("Enemy"))
        {
            SoundManager.instance?.PlaySound(SoundManager.instance.enemyHit);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        float percent = (float)currentHealth / maxHealth;
        if (healthBar != null)
            healthBar.SetValue(percent);
    }

    void Die()
    {
        // Update kill counter for enemies
        if (CompareTag("Enemy"))
        {
            KillCounter.AddKill();
        }

        if (healthBar != null)
            Destroy(healthBar.gameObject);

        // PLAYER DEATH to GAME OVER
        if (CompareTag("Player"))
        {
            // STOP MUSIC
            SoundManager.instance?.StopMusic();

            // PLAY GAME OVER SOUND
            SoundManager.instance?.PlaySound(SoundManager.instance.gameOver);

            if (string.IsNullOrEmpty(gameOverSceneName))
            {
                Debug.LogError("Health: Game Over scene name is not set.");
            }
            else
            {
                SceneManager.LoadScene(gameOverSceneName, LoadSceneMode.Single);
            }
        }
        else
        {
            // ENEMY DEATH SOUND
            SoundManager.instance?.PlaySound(SoundManager.instance.enemyHit);
        }

        Destroy(gameObject);
    }
}
