using UnityEngine;

public class AutoShootBullet : MonoBehaviour
{
    public GameObject BulletPrefab;
    public Transform ShootingPoint;
    public float BulletSpeed = 20f;
    public float bulletTime = 5f;

    [Header("Muzzle")]
    public GameObject muzzleParticle;
    public AudioSource shootingSound;

    public int BulletsPerShot = 10;
    public float SpreadAngle = 5f;

    public void FireBullet()
    {
        for (int i = 0; i < BulletsPerShot; i++)
        {
            SpawnBullet();
        }

        if (muzzleParticle != null)
            Instantiate(muzzleParticle, ShootingPoint.position, ShootingPoint.rotation);

        if (shootingSound != null)
            shootingSound.Play();
    }

    private void SpawnBullet()
    {
        Quaternion spread = Quaternion.Euler(
            Random.Range(-SpreadAngle, SpreadAngle),
            Random.Range(-SpreadAngle, SpreadAngle),
            0f
        );
        Quaternion shotRotation = ShootingPoint.rotation * spread;

        GameObject newBullet = Instantiate(BulletPrefab, ShootingPoint.position, shotRotation);
        Rigidbody rb = newBullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = (shotRotation * Vector3.forward) * BulletSpeed;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        }
    }
}