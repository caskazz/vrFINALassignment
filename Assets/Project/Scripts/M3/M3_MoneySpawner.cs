// Spawns money at a spawn point when the lever checks out an order.
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M3_MoneySpawner : MonoBehaviour
{
    [Header("Money")]
    public GameObject moneyPrefab;
    public Transform spawnPoint;
    public int amount = 1;
    public float spacing = 0.1f;

    [Header("Sound")]
    public AudioClip receiveSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    public void Spawn()
    {
        if (moneyPrefab == null) return;

        Transform point = spawnPoint != null ? spawnPoint : transform;

        for (int i = 0; i < amount; i++)
        {
            Vector3 offset = point.right * (i * spacing);
            Instantiate(moneyPrefab, point.position + offset, point.rotation);
        }

        if (receiveSound != null) audioSource.PlayOneShot(receiveSound);
    }
}