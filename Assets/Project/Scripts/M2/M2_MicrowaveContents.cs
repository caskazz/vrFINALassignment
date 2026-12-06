
// The script tracks what is inside the microwave.
// When cooking, the items are replaced by a Good Cake (Cookies + Butter + extra) or a Bad Cake.
using System.Collections.Generic;
using UnityEngine;

public class M2_MicrowaveContents : MonoBehaviour
{
    [Header("Cakes")]
    public GameObject goodCakePrefab;
    public GameObject badCakePrefab;
    public Transform spawnPoint;

    [Header("Audio")]
    public AudioSource ingredientSound;

    [Header("Settings")]
    public string[] ignoredTags = { "Player" };
    public Transform microwaveRoot;

    private readonly HashSet<GameObject> objectsInside = new HashSet<GameObject>();
    private readonly HashSet<GameObject> spawnedCakes = new HashSet<GameObject>();

    private GameObject GetItem(Collider other)
    {
        if (other.attachedRigidbody != null)
            return other.attachedRigidbody.gameObject;
        return other.gameObject;
    }

    private bool IsIgnored(GameObject item)
    {
        foreach (string t in ignoredTags)
        {
            if (item.CompareTag(t)) return true;
        }

        if (spawnedCakes.Contains(item)) return true;

        if (microwaveRoot != null && item.transform.IsChildOf(microwaveRoot))
            return true;

        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject item = GetItem(other);
        if (IsIgnored(item)) return;

        if (objectsInside.Add(item))
        {
            if (ingredientSound != null)
                ingredientSound.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        GameObject item = GetItem(other);
        objectsInside.Remove(item);
    }

    private void CleanUp()
    {
        objectsInside.RemoveWhere(o => o == null);
        spawnedCakes.RemoveWhere(o => o == null);
    }

    public bool HasCookies()
    {
        CleanUp();
        foreach (GameObject o in objectsInside)
            if (o.CompareTag("Cookies")) return true;
        return false;
    }

    public bool HasButter()
    {
        CleanUp();
        foreach (GameObject o in objectsInside)
            if (o.CompareTag("Butter")) return true;
        return false;
    }

    public bool HasExtra()
    {
        CleanUp();
        foreach (GameObject o in objectsInside)
            if (!o.CompareTag("Cookies") && !o.CompareTag("Butter")) return true;
        return false;
    }

    public int Count()
    {
        CleanUp();
        return objectsInside.Count;
    }

    public bool IsGoodCake()
    {
        return HasCookies() && HasButter() && HasExtra();
    }

    public void Cook()
    {
        if (Count() == 0) return;

        bool good = IsGoodCake();

        foreach (GameObject o in objectsInside)
            o.SetActive(false);
        objectsInside.Clear();

        GameObject prefab = good ? goodCakePrefab : badCakePrefab;
        if (prefab != null)
        {
            Transform point = spawnPoint != null ? spawnPoint : transform;
            GameObject cake = Instantiate(prefab, point.position, point.rotation);
            spawnedCakes.Add(cake);
        }
    }

    public void DestroyCakes()
    {
        foreach (GameObject cake in spawnedCakes)
            if (cake != null) Destroy(cake);
        spawnedCakes.Clear();
    }

    public void ResetContents()
    {
        objectsInside.Clear();
        DestroyCakes();
    }
}
