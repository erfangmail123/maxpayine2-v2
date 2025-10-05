using UnityEngine;

/*
Mobile-ready PlayerShooting.
- Uses ObjectPool if found in the scene (assign via inspector).
- Supports both Editor input (mouse/space) and MobileInput singleton.
- Fire rate limited by fireRate.
*/
public class PlayerShootingMobile : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab; // fallback if no pool assigned
    public ObjectPool bulletPool;
    public float fireRate = 0.2f;
    private float fireTimer = 0f;

    void Update()
    {
        fireTimer -= Time.deltaTime;
        bool wantFire = false;

        // Mobile input
        if (MobileInput.Instance != null)
        {
            // FireHeld is set on button down; for single-press behavior you can toggle it or use onClick
            wantFire = MobileInput.Instance.FireHeld;
        }

        // Editor / mouse fallback
        if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space))
        {
            wantFire = true;
        }

        if (wantFire && fireTimer <= 0f)
        {
            Fire();
            fireTimer = fireRate;
        }
    }

    void Fire()
    {
        GameObject bullet = null;
        if (bulletPool != null && bulletPool.prefab != null)
        {
            bullet = bulletPool.Spawn(firePoint.position, firePoint.rotation);
        }
        else if (bulletPrefab != null)
        {
            bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
        else
        {
            Debug.LogWarning("PlayerShootingMobile: No bullet prefab or pool assigned.");
            return;
        }

        // Optional: if bullet has a component like IBullet or Rigidbody, set velocity here.
    }
}
