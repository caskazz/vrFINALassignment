using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    [Header("Target Prefabs")]
    public GameObject[] targetPrefabs;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Spawn Timing")]
    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 4f;
    public int maxActiveTargets = 5;

    private Dictionary<Transform, GameObject> occupiedPoints = new Dictionary<Transform, GameObject>();
    private Coroutine spawnCoroutine;

    public event System.Action OnAllTargetsCleared;

    public void StartSpawning()
    {
        StopSpawning(); 
        spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        foreach (var pair in occupiedPoints)
        {
            if (pair.Value != null)
            {
                Destroy(pair.Value);
            }
        }
        occupiedPoints.Clear();
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (occupiedPoints.Count < maxActiveTargets)
            {
                SpawnTarget();
            }

            float wait = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(wait);
        }
    }

    private void SpawnTarget()
    {
        if (targetPrefabs.Length == 0 || spawnPoints.Length == 0) return;

        List<Transform> freePoints = new List<Transform>();
        foreach (Transform point in spawnPoints)
        {
            if (!occupiedPoints.ContainsKey(point))
            {
                freePoints.Add(point);
            }
        }

        if (freePoints.Count == 0) return;

        GameObject prefab = targetPrefabs[Random.Range(0, targetPrefabs.Length)];
        Transform chosenPoint = freePoints[Random.Range(0, freePoints.Count)];

        GameObject newTarget = Instantiate(prefab, chosenPoint.position, chosenPoint.rotation);
        occupiedPoints[chosenPoint] = newTarget;

        Target targetScript = newTarget.GetComponent<Target>();
        if (targetScript != null)
        {
            targetScript.onDestroyed += () => HandleTargetDestroyed(chosenPoint);
        }
    }

    private void HandleTargetDestroyed(Transform point)
    {
        occupiedPoints.Remove(point);

        if (occupiedPoints.Count == 0)
        {
            OnAllTargetsCleared?.Invoke();
        }
    }
}