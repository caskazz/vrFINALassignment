using UnityEngine;
using UnityEngine.InputSystem;

public class ProlongShot : MonoBehaviour
{
    public GameObject BulletPrefab;
    public Transform ShootingPoint;
    public float BulletSpeed = 20f;
    public float bulletTime = 5f;

    [Header("Burst Settings")]
    public int BulletsPerShot = 10;
    public float TimeBetweenBullets = 0.2f;

    [Header("Muzzle")]
    public GameObject muzzleParticle;
    public AudioSource shootingSound;

    private bool isFiring = false;

    public void FireBullet()
    {
        if (isFiring) return;
        StartCoroutine(FireBurst());
    }

    private System.Collections.IEnumerator FireBurst()
    {
        isFiring = true;

        for (int i = 0; i < BulletsPerShot; i++)
        {
            SpawnBullet();
            yield return new WaitForSeconds(TimeBetweenBullets);
        }

        isFiring = false;
    }

    private void SpawnBullet()
    {
        GameObject newBullet = Instantiate(BulletPrefab, ShootingPoint.position, ShootingPoint.rotation);
        Rigidbody rb = newBullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = ShootingPoint.forward * BulletSpeed;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        }

        if (muzzleParticle != null)
        {
            Instantiate(muzzleParticle, ShootingPoint.position, ShootingPoint.rotation);
        }

        if (shootingSound != null)
        {
            shootingSound.Play();
        }
    }
}