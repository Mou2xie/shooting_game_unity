using UnityEngine;

public class KillCounter : MonoBehaviour
{
    public static int kills = 0;
    public static int lastWave = 1;

    public GameObject upgradeOrbPrefab;
    public Transform player;

    public static KillCounter instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayGameMusic();
        }
    }

    public static void AddKill()
    {
        kills++;

        // Update wave number every kill
        lastWave = (kills / 5) + 1;

        // Spawn orb every 5 kills
        if (kills % 5 == 0)
        {
            instance.SpawnOrb();
        }
    }

    void SpawnOrb()
    {
        // Spawn near player (FIXED: use UnityEngine.Random)
        Vector3 spawnPos = player.position +
            new Vector3(UnityEngine.Random.Range(-2f, 2f),
                        UnityEngine.Random.Range(-2f, 2f),
                        0);

        GameObject orb = Instantiate(upgradeOrbPrefab, spawnPos, Quaternion.identity);

        // Assign a RANDOM upgrade type safely
        UpgradeOrb u = orb.GetComponent<UpgradeOrb>();
        if (u != null)
        {
            int r = UnityEngine.Random.Range(0, 4); // 0 = Damage, 1 = FireRate, 2 = Speed, 3 = Health
            u.upgrade = (UpgradeOrb.UpgradeType)r;
        }
    }

    // Optional but recommended for Game Over restart
    public static void Reset()
    {
        kills = 0;
        lastWave = 1;
    }
}
