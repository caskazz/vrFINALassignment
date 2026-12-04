using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // XRI 3.x. On XRI 2.x, delete this line.

public class M2_DoorHandle : MonoBehaviour
{
    [SerializeField] XRGrabInteractable handle;   // drag the Handle here
    [SerializeField] Transform handleAnchor;      // drag the empty child of the door here
    [SerializeField] Vector3 hingeLocal = new Vector3(-0.5f, 0, 0); // door edge in local space (-0.5 = left edge of a Unity cube)
    [SerializeField] float minAngle = 0f;
    [SerializeField] float maxAngle = 90f;
    [SerializeField] float closedTolerance = 1f;  // door counts as closed below this angle

    Vector3 hingePoint, closedPos;
    Quaternion closedRot;
    float currentAngle, angleAtGrab, handAngleAtGrab;
    Transform hand;
    bool locked;

    public bool IsClosed => currentAngle <= closedTolerance;
    public bool IsLocked => locked;

    void Awake()
    {
        hingePoint = transform.TransformPoint(hingeLocal);
        closedPos = transform.position;
        closedRot = transform.rotation;

        // Stop the handle from following the hand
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

    // Called by the microwave controller
    public void Lock()
    {
        locked = true;
        hand = null; // let go of the door
    }

    public void Unlock()
    {
        locked = false;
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
    }

    void LateUpdate()
    {
        // Keep the handle on the empty object, after the door has moved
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

    // Draws a yellow line at the hinge in the Scene view so you can check where it is
    void OnDrawGizmosSelected()
    {
        Vector3 p = Application.isPlaying ? hingePoint : transform.TransformPoint(hingeLocal);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(p + Vector3.down, p + Vector3.up);
    }
}