using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M3_MoneySpawner : MonoBehaviour
{
    [Header("Money")]
    public GameObject moneyPrefab;
    public Transform spawnPoint;

    public void Spawn()
    {
        if (moneyPrefab == null) return;

        Transform point = spawnPoint != null ? spawnPoint : transform;

        {
            Instantiate(moneyPrefab, point.position, point.rotation);
        }

    }

    [ContextMenu("Test Spawn")]
    private void TestSpawn() => Spawn();
}