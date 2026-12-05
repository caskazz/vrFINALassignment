// Detects money dropped in the drawer, snaps it to a spot and plays a sound. Money can be grabbed out again.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(AudioSource))]
public class M3_DrawerMoneyZone : MonoBehaviour
{
    public string moneyTag = "Money";

    [Header("Snapping")]
    public Transform snapPoint;
    public float spacing = 0.05f;

    [Header("Sound")]
    public AudioClip moneyPutSound;

    [Header("Events")]
    public UnityEvent onMoneyPut;

    private AudioSource audioSource;
    private readonly HashSet<GameObject> inZone = new HashSet<GameObject>();
    private readonly List<GameObject> snapped = new List<GameObject>();
    private readonly List<GameObject> waitingForRestore = new List<GameObject>();

    public int TotalSnaps { get; private set; }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private GameObject GetItem(Collider other)
    {
        if (other.attachedRigidbody != null)
            return other.attachedRigidbody.gameObject;
        return other.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject item = GetItem(other);
        if (item.CompareTag(moneyTag))
            inZone.Add(item);
    }

    private void OnTriggerExit(Collider other)
    {
        inZone.Remove(GetItem(other));
    }

    private bool IsHeld(GameObject o)
    {
        XRGrabInteractable grab = o.GetComponent<XRGrabInteractable>();
        return grab != null && grab.isSelected;
    }

    private void CleanUp()
    {
        inZone.RemoveWhere(o => o == null);
        snapped.RemoveAll(o => o == null);
        waitingForRestore.RemoveAll(o => o == null);
    }

    public bool HasMoney
    {
        get
        {
            CleanUp();
            return snapped.Count > 0;
        }
    }

    public int MoneyCount
    {
        get
        {
            CleanUp();
            return snapped.Count;
        }
    }

    private void Update()
    {
        CleanUp();

        for (int i = snapped.Count - 1; i >= 0; i--)
        {
            GameObject o = snapped[i];
            if (IsHeld(o))
            {
                o.transform.SetParent(null, true);
                snapped.RemoveAt(i);
                waitingForRestore.Add(o);
            }
        }

        for (int i = waitingForRestore.Count - 1; i >= 0; i--)
        {
            GameObject o = waitingForRestore[i];
            if (IsHeld(o)) continue;

            Rigidbody rb = o.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }
            waitingForRestore.RemoveAt(i);
        }

        foreach (GameObject o in inZone)
        {
            if (snapped.Contains(o) || waitingForRestore.Contains(o)) continue;
            if (IsHeld(o)) continue;

            Snap(o);
        }
    }

    private void Snap(GameObject o)
    {
        Transform point = snapPoint != null ? snapPoint : transform;

        Rigidbody rb = o.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        o.transform.SetPositionAndRotation(
            point.position + point.right * (snapped.Count * spacing),
            point.rotation);

        o.transform.SetParent(transform.parent, true);

        snapped.Add(o);
        TotalSnaps++;

        if (moneyPutSound != null) audioSource.PlayOneShot(moneyPutSound);

        onMoneyPut.Invoke();
    }

    public void ClearMoney()
    {
        foreach (GameObject o in snapped) if (o != null) Destroy(o);
        foreach (GameObject o in waitingForRestore) if (o != null) Destroy(o);
        foreach (GameObject o in inZone) if (o != null) Destroy(o);

        snapped.Clear();
        waitingForRestore.Clear();
        inZone.Clear();
        TotalSnaps = 0;
    }
}