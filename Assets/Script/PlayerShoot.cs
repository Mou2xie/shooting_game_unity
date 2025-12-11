using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public int bulletDamage = 1;        // Damage per bullet
    public float bulletSpeed = 10f;
    public float fireRate = 0.3f;

    float nextFire = 0f;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }

        // Rotate firepoint toward mouse
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouse - firePoint.position;
        firePoint.right = direction.normalized;

    }

    void Shoot()
    {
        GameObject b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        SoundManager.instance.PlaySound(SoundManager.instance.playerShoot);


        // APPLY SPEED
        b.GetComponent<Rigidbody2D>().linearVelocity = firePoint.right * bulletSpeed;

        // APPLY DAMAGE
        b.GetComponent<Bullet>().damage = bulletDamage;

        // IDENTIFY SHOOTER
        b.GetComponent<Bullet>().shooterTag = "Player";
    }
}
