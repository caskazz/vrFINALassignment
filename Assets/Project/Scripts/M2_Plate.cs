using System.Collections.Generic;
using UnityEngine;

public class M2_Plate : MonoBehaviour
{
    [Tooltip("Tags that are ignored (e.g. player hands)")]
    public string[] ignoredTags = { "Player" };

    private readonly HashSet<GameObject> objectsOnPlate = new HashSet<GameObject>();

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
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject item = GetItem(other);
        if (IsIgnored(item)) return;
        objectsOnPlate.Add(item);
    }

    private void OnTriggerExit(Collider other)
    {
        objectsOnPlate.Remove(GetItem(other));
    }

    private void CleanUp()
    {
        objectsOnPlate.RemoveWhere(o => o == null);
    }

    public int Count()
    {
        CleanUp();
        return objectsOnPlate.Count;
    }

    // True if the plate has a Good Cake and nothing else
    public bool HasOnlyGoodCake()
    {
        CleanUp();
        if (objectsOnPlate.Count == 0) return false;

        foreach (GameObject o in objectsOnPlate)
            if (!o.CompareTag("GoodCake")) return false;

        return true;
    }
}