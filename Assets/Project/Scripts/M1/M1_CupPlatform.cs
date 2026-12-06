// M1_CupPlatform: holds an object in place when it is put on the platform (any object with a Rigidbody and XR Grab Interactable, except the ignored tags). A cup plays the place sound, any other object plays the error sound. Releases it when grabbed again. Paused during a reset.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class M1_CupPlatform : MonoBehaviour
{
    public Transform cupPoint;
    public AudioSource placeSource;
    public AudioSource errorSource;
    public float leaveDistance = 0.2f;
    public string[] ignoredTags = { "Player" };

    [Header("Events")]
    public UnityEvent onCupPlaced;

    public GameObject Current { get; private set; }
    public bool HasObject => Current != null;
    public bool HasCup => Current != null && Current.CompareTag("Cup");

    readonly List<Rigidbody> ignored = new List<Rigidbody>();
    RigidbodyConstraints originalConstraints;
    bool placing;
    bool paused;

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }

    void Update()
    {
        for (int i = ignored.Count - 1; i >= 0; i--)
            if (ignored[i] == null ||
                Vector3.Distance(ignored[i].position, cupPoint.position) > leaveDistance)
                ignored.RemoveAt(i);
    }

    bool IsIgnoredTag(Collider other, Rigidbody rb)
    {
        foreach (string t in ignoredTags)
        {
            if (rb.CompareTag(t) || other.CompareTag(t)) return true;
        }
        return false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (paused) return;

        var rb = other.attachedRigidbody;
        if (rb == null || placing || Current != null || ignored.Contains(rb)) return;
        if (IsIgnoredTag(other, rb)) return;

        var grab = rb.GetComponent<XRGrabInteractable>();
        if (grab == null) return;

        StartCoroutine(Place(rb, grab));
    }

    IEnumerator Place(Rigidbody rb, XRGrabInteractable grab)
    {
        placing = true;

        if (grab.isSelected)
            grab.interactionManager.SelectExit(grab.firstInteractorSelecting, grab);

        yield return null;

        if (paused)
        {
            placing = false;
            yield break;
        }

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.transform.SetPositionAndRotation(cupPoint.position, cupPoint.rotation);

        originalConstraints = rb.constraints == RigidbodyConstraints.FreezeAll
            ? RigidbodyConstraints.None
            : rb.constraints;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        bool isCup = rb.CompareTag("Cup");

        Current = rb.gameObject;
        grab.selectEntered.AddListener(OnGrabbed);

        AudioSource source = isCup ? placeSource : errorSource;
        if (source != null) source.Play();

        placing = false;

        if (isCup) onCupPlaced.Invoke();
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        var grab = (XRGrabInteractable)args.interactableObject;
        grab.selectEntered.RemoveListener(OnGrabbed);

        var rb = grab.GetComponent<Rigidbody>();
        rb.constraints = originalConstraints;
        ignored.Add(rb);
        Current = null;
    }

    public void ResetPlatform()
    {
        StopAllCoroutines();
        placing = false;

        if (Current != null)
        {
            var grab = Current.GetComponent<XRGrabInteractable>();
            if (grab != null) grab.selectEntered.RemoveListener(OnGrabbed);

            var rb = Current.GetComponent<Rigidbody>();
            if (rb != null) rb.constraints = originalConstraints;

            Current = null;
        }

        ignored.Clear();
    }
}