using UnityEngine;

public class PlayerShootController : MonoBehaviour
{
    [SerializeField] private GameObject projectile;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float force = 5f;
    [SerializeField] GameObject firepoint;
    [SerializeField] private float bulletLifeTime = 2f;
    private float lastShoot;

    private bool canShoot()
    {
        if (Time.time - lastShoot >= fireRate) return true;
        else return false;
    }

    private void Shoot()
    {
        GameObject cloneProjectile = Instantiate(projectile, firepoint.transform.position, firepoint.transform.rotation);
        cloneProjectile.GetComponent<Rigidbody>().AddForce(transform.forward * force, ForceMode.Impulse);
        Destroy(cloneProjectile, bulletLifeTime);
        lastShoot = Time.time;
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            if (canShoot())
            {
                Shoot();
            }
        }
    }
}
