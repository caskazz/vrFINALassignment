using UnityEngine;

public class ShootBullet : MonoBehaviour
{
    public GameObject BulletPrefab;
    public Transform ShootingPoint;
    public float BulletSpeed = 20f;
    public float bulletTime = 5f;

    [Header("Muzzle")]
    public GameObject muzzleParticle;
    public AudioSource shootingSound;

    public void FireBullet()
    {
        GameObject newBullet = Instantiate(BulletPrefab, ShootingPoint.position, ShootingPoint.rotation);
        newBullet.GetComponent<Rigidbody>().linearVelocity = ShootingPoint.forward * BulletSpeed;

        Rigidbody rb = newBullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = ShootingPoint.forward * BulletSpeed;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;


            if (muzzleParticle != null)
        {
            Instantiate(muzzleParticle, ShootingPoint.position, ShootingPoint.rotation);
        }

        if (shootingSound != null)
        {
            shootingSound.Play();
        }
    }
}}

        