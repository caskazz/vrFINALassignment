// M1_PlugConnection: a grabbable plug that snaps into the socket when it gets close, and comes out again when grabbed.
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class M1_PlugConnection : MonoBehaviour
{
    public Collider socketCollider;
    public Transform connectionPoint;
    public AudioSource audioSource;
    public AudioClip plugClip;
    public float leaveDistance = 0.1f;
    public bool IsPlugged { get; private set; }

    [Header("Events")]
    public UnityEvent onPlugged;

    XRGrabInteractable grab;
    Rigidbody rb;
    bool connecting;
    bool canConnect = true;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        grab.selectEntered.AddListener(_ => StartCoroutine(Unplug()));
    }

    void Update()
    {
        if (!IsPlugged && !canConnect &&
            Vector3.Distance(transform.position, connectionPoint.position) > leaveDistance)
            canConnect = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != socketCollider || IsPlugged || connecting || !canConnect) return;
        StartCoroutine(Connect());
    }

    IEnumerator Connect()
    {
        connecting = true;

        if (grab.isSelected)
            grab.interactionManager.SelectExit(grab.firstInteractorSelecting, grab);

        yield return null;

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
        transform.SetPositionAndRotation(connectionPoint.position, connectionPoint.rotation);
        IsPlugged = true;
        if (plugClip) audioSource.PlayOneShot(plugClip);
        connecting = false;

        onPlugged.Invoke();
    }

    IEnumerator Unplug()
    {
        if (!IsPlugged) yield break;
        canConnect = false;
        yield return null;
        IsPlugged = false;
        rb.isKinematic = false;
    }

    public void ResetPlug()
    {
        StopAllCoroutines();
        connecting = false;
        canConnect = true;
        IsPlugged = false;
    }
}