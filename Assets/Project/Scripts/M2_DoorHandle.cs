using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Hinged door (fridge, oven...). While the handle is held, the door follows the angle of the
/// hand around the hinge, between a closed and an open angle. Raises events when opened/closed.
/// </summary>
[RequireComponent(typeof(XRSimpleInteractable))]
public class M2_DoorHandle : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] Transform door;                    // pivot placed at the hinge edge; the handle is its child
    [SerializeField] Vector3 localAxis = Vector3.up;    // hinge axis (vertical for a fridge)
    [SerializeField] float minAngle = 0f;
    [SerializeField] float maxAngle = 100f;
    [SerializeField] float openThreshold = 30f;         // beyond this the door counts as open
    [SerializeField] float snapShutAngle = 8f;          // released below this it closes by itself
    [SerializeField] float minHandDistance = 0.05f;

    [Header("Feedback")]
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip closeClip;
    [SerializeField, Range(0f, 1f)] float clipVolume = 0.7f;

    [Header("Events")]
    public UnityEvent onOpened;
    public UnityEvent onClosed;

    public bool IsOpen { get; private set; }

    XRSimpleInteractable interactable;
    Quaternion baseLocalRot;
    Vector3 refLocal;
    Transform hand;
    Coroutine follow;
    float angle;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (!door) door = transform;
        baseLocalRot = door.localRotation;
        localAxis = localAxis.normalized;
        Vector3 r = Vector3.Cross(localAxis, Vector3.right);
        if (r.sqrMagnitude < 0.01f) r = Vector3.Cross(localAxis, Vector3.forward);
        refLocal = r.normalized;
        angle = minAngle;
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);
        StopFollow();
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject.GetAttachTransform(interactable);
        StopFollow();
        follow = StartCoroutine(FollowHand());
    }

    void OnRelease(SelectExitEventArgs args)
    {
        StopFollow();
        if (angle <= snapShutAngle)
        {
            angle = minAngle;
            Apply();
            if (IsOpen) { IsOpen = false; Play(closeClip); onClosed.Invoke(); }
        }
    }

    IEnumerator FollowHand()
    {
        float last = float.NaN;
        while (hand)
        {
            float a = HandAngle();
            if (!float.IsNaN(a))
            {
                if (!float.IsNaN(last))
                {
                    angle = Mathf.Clamp(angle + Mathf.DeltaAngle(last, a), minAngle, maxAngle);
                    Apply();
                    if (!IsOpen && angle >= openThreshold) { IsOpen = true; Play(openClip); onOpened.Invoke(); }
                }
                last = a;
            }
            yield return null;
        }
    }

    float HandAngle()
    {
        Quaternion zero = (door.parent ? door.parent.rotation : Quaternion.identity) * baseLocalRot;
        Vector3 d = Quaternion.Inverse(zero) * (hand.position - door.position);
        d = Vector3.ProjectOnPlane(d, localAxis);
        return d.magnitude < minHandDistance ? float.NaN : Vector3.SignedAngle(refLocal, d, localAxis);
    }

    void Apply() => door.localRotation = baseLocalRot * Quaternion.AngleAxis(angle, localAxis);
    void Play(AudioClip c) { if (c) AudioSource.PlayClipAtPoint(c, door.position, clipVolume); }
    void StopFollow() { if (follow != null) StopCoroutine(follow); follow = null; }

    public void ResetDoor()
    {
        StopFollow();
        angle = minAngle;
        Apply();
        IsOpen = false;
    }
}