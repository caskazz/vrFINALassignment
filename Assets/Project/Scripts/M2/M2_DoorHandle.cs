// M2_DoorHandle: door that opens by grabbing its handle and rotating around a hinge. Works with positive or negative angles. Plays an open and a close sound. Can be locked while the microwave works.
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(AudioSource))]
public class M2_DoorHandle : MonoBehaviour
{
    [SerializeField] XRGrabInteractable handle;
    [SerializeField] Transform handleAnchor;
    [SerializeField] Vector3 hingeLocal = new Vector3(-0.5f, 0, 0);
    [SerializeField] float minAngle = 0f;
    [SerializeField] float maxAngle = 90f;
    [SerializeField] float closedTolerance = 1f;

    [Header("Sounds")]
    [SerializeField] AudioClip openSound;
    [SerializeField] AudioClip closeSound;

    AudioSource audioSource;
    Vector3 hingePoint, closedPos;
    Quaternion closedRot;
    float currentAngle, angleAtGrab, handAngleAtGrab;
    Transform hand;
    bool locked;
    bool wasClosed = true;

    public bool IsClosed => Mathf.Abs(currentAngle) <= closedTolerance;
    public bool IsLocked => locked;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        hingePoint = transform.TransformPoint(hingeLocal);
        closedPos = transform.position;
        closedRot = transform.rotation;

        handle.trackPosition = false;
        handle.trackRotation = false;
        handle.throwOnDetach = false;

        Rigidbody rb = handle.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    void OnEnable()
    {
        handle.selectEntered.AddListener(OnGrab);
        handle.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        handle.selectEntered.RemoveListener(OnGrab);
        handle.selectExited.RemoveListener(OnRelease);
    }

    public void Lock()
    {
        locked = true;
        hand = null;
    }

    public void Unlock()
    {
        locked = false;
    }

    public void ResetDoor()
    {
        locked = false;
        hand = null;
        currentAngle = 0f;
        wasClosed = true;
        transform.position = closedPos;
        transform.rotation = closedRot;
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        if (locked) return;

        hand = args.interactorObject.transform;
        angleAtGrab = currentAngle;
        handAngleAtGrab = HandAngle();
    }

    void OnRelease(SelectExitEventArgs args) => hand = null;

    void Update()
    {
        if (locked || hand == null) return;

        float delta = Mathf.DeltaAngle(handAngleAtGrab, HandAngle());
        currentAngle = Mathf.Clamp(angleAtGrab + delta, minAngle, maxAngle);

        Quaternion rot = Quaternion.AngleAxis(currentAngle, Vector3.up);
        transform.position = hingePoint + rot * (closedPos - hingePoint);
        transform.rotation = rot * closedRot;

        PlayDoorSounds();
    }

    void PlayDoorSounds()
    {
        bool closedNow = IsClosed;

        if (wasClosed && !closedNow && openSound != null)
            audioSource.PlayOneShot(openSound);
        else if (!wasClosed && closedNow && closeSound != null)
            audioSource.PlayOneShot(closeSound);

        wasClosed = closedNow;
    }

    void LateUpdate()
    {
        if (handleAnchor != null)
        {
            handle.transform.SetPositionAndRotation(handleAnchor.position, handleAnchor.rotation);
        }
    }

    float HandAngle()
    {
        Vector3 dir = hand.position - hingePoint;
        return Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 p = Application.isPlaying ? hingePoint : transform.TransformPoint(hingeLocal);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(p + Vector3.down, p + Vector3.up);
    }
}