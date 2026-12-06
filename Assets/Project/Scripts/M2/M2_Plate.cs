
// Tracks what lies on the plate, so the bell can check if there is only a Good Cake.
using System.Collections.Generic;
using UnityEngine;

public class M2_Plate : MonoBehaviour
{
    public string[] ignoredTags = { "Player" };

    [Header("Audio")]
    public AudioSource correctSound;
    public AudioSource errorSound;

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

        if (objectsOnPlate.Add(item))
        {
            if (item.CompareTag("GoodCake"))
            {
                if (correctSound != null)
                    correctSound.Play();
            }
            else
            {
                if (errorSound != null)
                    errorSound.Play();
            }
        }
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

    public bool HasOnlyGoodCake()
    {
        CleanUp();
        if (objectsOnPlate.Count == 0) return false;

        foreach (GameObject o in objectsOnPlate)
            if (!o.CompareTag("GoodCake")) return false;

        return true;
    }

    public void Clear()
    {
        objectsOnPlate.Clear();
    }
}
