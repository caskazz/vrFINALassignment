using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M2_ServeBell : MonoBehaviour
{
    [Header("References")]
    public M2_Plate plate;

    [Header("Press animation")]
    public Vector3 pressDirection = new Vector3(0, -1, 0);
    public float pressDistance = 0.01f;
    public float pressTime = 0.1f;

    [Header("Sounds")]
    public AudioClip ringSound;
    public AudioClip errorSound;
    public AudioClip taskCompleteSound;

    [Header("Task complete")]
    public GameObject taskCompletePrefab;
    public Transform spawnPoint;

    private AudioSource audioSource;
    private Vector3 startLocalPos;
    private bool animating;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        startLocalPos = transform.localPosition;
    }

    private bool IsPlayerHand(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player")) return true;
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // All other collisions are ignored
        if (!IsPlayerHand(other)) return;
        if (animating) return;

        StartCoroutine(PressRoutine());

        if (ringSound != null) audioSource.PlayOneShot(ringSound);

        if (plate != null && plate.HasOnlyGoodCake())
        {
            // Success
            if (taskCompleteSound != null) audioSource.PlayOneShot(taskCompleteSound);

            if (taskCompletePrefab != null)
            {
                Transform point = spawnPoint != null ? spawnPoint : transform;
                Instantiate(taskCompletePrefab, point.position, point.rotation);
            }
        }
        else
        {
            // Empty plate or anything else
            if (errorSound != null) audioSource.PlayOneShot(errorSound);
        }
    }

    private IEnumerator PressRoutine()
    {
        animating = true;
        Vector3 pressedPos = startLocalPos + pressDirection.normalized * pressDistance;

        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(startLocalPos, pressedPos, t / pressTime);
            yield return null;
        }
        transform.localPosition = pressedPos;

        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(pressedPos, startLocalPos, t / pressTime);
            yield return null;
        }
        transform.localPosition = startLocalPos;

        animating = false;
    }
}