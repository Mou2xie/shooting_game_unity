using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public float shootDistance = 8f;
    public float bulletSpeed = 8f;
    public float shootCooldown = 1.2f;

    public GameObject bulletPrefab;
    public Transform firePoint;

    float lastShot = 0f;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // MOVEMENT
        Vector2 direction = player.position - transform.position;
        transform.position += (Vector3)direction.normalized * speed * Time.deltaTime;

        // ROTATE TOWARD PLAYER
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // SHOOT
        if (direction.magnitude < shootDistance)
        {
            if (Time.time > lastShot + shootCooldown)
            {
                Shoot();
                lastShot = Time.time;
            }
        }
    }

    void Shoot()
    {
        GameObject b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        b.GetComponent<Rigidbody2D>().linearVelocity = firePoint.right * bulletSpeed;

        b.GetComponent<Bullet>().shooterTag = "Enemy";
    }

}
