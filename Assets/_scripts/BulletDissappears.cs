using UnityEngine;

public class BulletDissappears : MonoBehaviour
{
    [Header("hitParticle")]
    public GameObject hitParticle;

    private bool hasHit = false;

    private void OnTriggerEnter(Collider trigger)
    {
        if (hasHit) return;

        if (trigger.gameObject.CompareTag("Player") || trigger.CompareTag("Bullet"))
        {
            return;
        }

        bool hitScoringTarget = false;

        if (trigger.gameObject.CompareTag("Blue"))
        {
            ScoreManager.score += 2;
            hitScoringTarget = true;
        }
        else if (trigger.gameObject.CompareTag("Red"))
        {
            ScoreManager.score += 5;
            hitScoringTarget = true;
        }
        else if (trigger.gameObject.CompareTag("Yellow"))
        {
            ScoreManager.score += 10;
            hitScoringTarget = true;
        }
        else if (trigger.gameObject.CompareTag("Extra Yellow"))
        {
            ScoreManager.score += 100;
            hitScoringTarget = true;
        }
        else if (trigger.gameObject.CompareTag("Extra Red"))
        {
            ScoreManager.score += 50;
            hitScoringTarget = true;
        }
        else if (trigger.gameObject.CompareTag("Extra Blue"))
        {
            ScoreManager.score += 20;
            hitScoringTarget = true;
        }

        hasHit = true;

        if (hitScoringTarget)
        {
            Target target = trigger.gameObject.GetComponentInParent<Target>();
            if (target != null)
            {
                target.Hit();
            }
        }

        Vector3 spawnPosition = transform.position;
        Quaternion spawnRotation = transform.rotation;

        if (hitParticle != null)
        {
            Instantiate(hitParticle, spawnPosition, spawnRotation);
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        GetComponent<Collider>().enabled = false;

        Destroy(gameObject, 0.2f);
    }
}