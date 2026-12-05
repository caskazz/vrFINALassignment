using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class M1_CupPlatform : MonoBehaviour
{
    public Transform cupPoint;
    public AudioSource placeSource;
    public float leaveDistance = 0.2f;

    public GameObject Current { get; private set; }
    public bool HasCup => Current != null && Current.CompareTag("Cup");

    readonly List<Rigidbody> ignored = new List<Rigidbody>();
    RigidbodyConstraints originalConstraints;
    bool placing;

    void Update()
    {
        for (int i = ignored.Count - 1; i >= 0; i--)
            if (ignored[i] == null ||
                Vector3.Distance(ignored[i].position, cupPoint.position) > leaveDistance)
                ignored.RemoveAt(i);
    }

    void OnTriggerEnter(Collider other)
    {
        var rb = other.attachedRigidbody;
        if (rb == null || placing || Current != null || ignored.Contains(rb)) return;
        if (!rb.CompareTag("Cup")) return; // only the cup, not other objects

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

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.transform.SetPositionAndRotation(cupPoint.position, cupPoint.rotation);

        originalConstraints = rb.constraints;
        rb.constraints = RigidbodyConstraints.FreezeAll; // not kinematic

        Current = rb.gameObject;
        grab.selectEntered.AddListener(OnGrabbed);
        if (placeSource) placeSource.Play();
        placing = false;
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
}