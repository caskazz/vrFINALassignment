using System.Collections.Generic;
using UnityEngine;

public class M2_MicrowaveContents : MonoBehaviour
{
    [Header("Cakes")]
    public GameObject goodCakePrefab;
    public GameObject badCakePrefab;
    public Transform spawnPoint;

    [Header("Settings")]
    [Tooltip("Tags that are ignored (e.g. player hands)")]
    public string[] ignoredTags = { "Player" };

    [Tooltip("The microwave root, so its own parts are ignored")]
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
        objectsInside.Add(item);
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

    // Any object that is not Cookies or Butter (any other tag or Untagged)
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

    // True only if Cookies + Butter + Extra are all inside
    public bool IsGoodCake()
    {
        return HasCookies() && HasButter() && HasExtra();
    }

    // Called when the button is pressed
    public void Cook()
    {
        // Empty microwave: nothing happens
        if (Count() == 0) return;

        bool good = IsGoodCake();

        // Remove all objects inside
        foreach (GameObject o in objectsInside)
            Destroy(o);
        objectsInside.Clear();

        // Spawn the result
        GameObject prefab = good ? goodCakePrefab : badCakePrefab;
        if (prefab != null)
        {
            Transform point = spawnPoint != null ? spawnPoint : transform;
            GameObject cake = Instantiate(prefab, point.position, point.rotation);
            spawnedCakes.Add(cake);
        }
    }
}