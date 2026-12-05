using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // XRI 3.x. On XRI 2.x, delete this line.

[RequireComponent(typeof(AudioSource))]
public class M3_DrawerMoneyZone : MonoBehaviour
{
    [Tooltip("Only objects with this tag count as money")]
    public string moneyTag = "Money";

    [Header("Snapping")]
    [Tooltip("Empty object where the money lies inside the drawer")]
    public Transform snapPoint;
    [Tooltip("Gap between several money objects (along the Snap Point's red axis)")]
    public float spacing = 0.05f;

    [Header("Sound")]
    public AudioClip moneyPutSound;

    private AudioSource audioSource;
    private readonly HashSet<GameObject> inZone = new HashSet<GameObject>();
    private readonly List<GameObject> snapped = new List<GameObject>();
    private readonly List<GameObject> waitingForRestore = new List<GameObject>();

    // Counts every time money snaps in (the drawer uses it to see new money)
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

    // Money that lies snapped inside the drawer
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

        // 1. Snapped money that the player grabs again: let it go free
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

        // 2. After the player lets go, the money gets its physics back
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

        // 3. Money that is inside the zone and not held snaps to the spot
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
            rb.linearVelocity = Vector3.zero;   // Unity 6. On older Unity use rb.velocity
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        o.transform.SetPositionAndRotation(
            point.position + point.right * (snapped.Count * spacing),
            point.rotation);

        // Follows the drawer (the parent of this zone)
        o.transform.SetParent(transform.parent, true);

        snapped.Add(o);
        TotalSnaps++;

        // Sound when the money is put in
        if (moneyPutSound != null) audioSource.PlayOneShot(moneyPutSound);
    }
}