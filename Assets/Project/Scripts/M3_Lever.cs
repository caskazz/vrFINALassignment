using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // XRI 3.x. On XRI 2.x, delete this line.

[RequireComponent(typeof(AudioSource))]
public class M3_Lever : MonoBehaviour
{
    [Header("References")]
    [SerializeField] XRGrabInteractable handle;   // drag the Handle here
    [SerializeField] Transform handleAnchor;      // drag the empty child of the lever here
    public M3_CashRegister register;

    [Header("Rotation")]
    [SerializeField] Vector3 hingeLocal = Vector3.zero;     // pivot point in local space
    [Tooltip("Local axis the lever rotates around")]
    public Vector3 rotationAxis = Vector3.right;
    public float minAngle = 0f;
    public float maxAngle = 90f;
    [Tooltip("Tick this if the lever rotates the wrong way")]
    public bool invert = false;

    [Header("Pull")]
    [Tooltip("Pull the lever this far and it drops down by itself")]
    public float triggerAngle = 20f;
    public float pullSpeed = 270f;       // degrees per second, going down
    public float holdTime = 0.3f;        // stays down this long
    public float returnSpeed = 180f;     // degrees per second, going back up

    [Header("Sound")]
    public AudioClip pullSound;

    [Header("Events")]
    [Tooltip("Called EVERY time the lever reaches the bottom (connect the drawer's Open here)")]
    public UnityEvent onPulledDown;
    [Tooltip("Called only when scanned items were checked out (connect the money spawner here)")]
    public UnityEvent onCheckout;

    public bool IsAnimating => animating;

    private AudioSource audioSource;
    private Vector3 hingePoint, closedPos, worldAxis;
    private Quaternion closedRot;
    private float currentAngle, angleAtGrab;
    private Vector3 grabDir;
    private Transform hand;
    private bool animating;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        hingePoint = transform.TransformPoint(hingeLocal);
        closedPos = transform.position;
        closedRot = transform.rotation;

        worldAxis = transform.TransformDirection(rotationAxis.normalized);
        if (invert) worldAxis = -worldAxis;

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

    private void OnEnable()
    {
        handle.selectEntered.AddListener(OnGrab);
        handle.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        handle.selectEntered.RemoveListener(OnGrab);
        handle.selectExited.RemoveListener(OnRelease);
    }

    private Vector3 HandDir()
    {
        return Vector3.ProjectOnPlane(hand.position - hingePoint, worldAxis);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (animating) return;

        hand = args.interactorObject.transform;
        angleAtGrab = currentAngle;
        grabDir = HandDir();
    }

    private void OnRelease(SelectExitEventArgs args) => hand = null;

    private void Update()
    {
        if (animating) return;

        if (hand != null)
        {
            Vector3 dir = HandDir();
            if (grabDir.sqrMagnitude > 0.0001f && dir.sqrMagnitude > 0.0001f)
            {
                float delta = Vector3.SignedAngle(grabDir, dir, worldAxis);
                currentAngle = Mathf.Clamp(angleAtGrab + delta, minAngle, maxAngle);
            }

            // Pulled far enough: the lever takes over
            if (currentAngle >= triggerAngle)
            {
                StartCoroutine(PullRoutine());
                return;
            }
        }
        else
        {
            // Not pulled far enough: springs back up
            currentAngle = Mathf.MoveTowards(currentAngle, minAngle, returnSpeed * Time.deltaTime);
        }

        ApplyAngle();
    }

    private void LateUpdate()
    {
        // Keep the handle on the empty object, after the lever has moved
        if (handleAnchor != null)
        {
            handle.transform.SetPositionAndRotation(handleAnchor.position, handleAnchor.rotation);
        }
    }

    private IEnumerator PullRoutine()
    {
        animating = true;

        // Items scanned and not checked out yet?
        bool hasOrder = register != null && register.ItemCount > 0 && !register.CheckedOut;

        // Let go of the lever
        hand = null;
        if (handle.interactionManager != null)
            handle.interactionManager.CancelInteractableSelection((IXRSelectInteractable)handle);

        // 1. Drops down to 90 degrees
        while (currentAngle < maxAngle)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, maxAngle, pullSpeed * Time.deltaTime);
            ApplyAngle();
            yield return null;
        }

        // 2. At the bottom
        if (pullSound != null) audioSource.PlayOneShot(pullSound);

        if (hasOrder)
        {
            register.Checkout();
            onCheckout.Invoke();   // money spawns only here
        }

        onPulledDown.Invoke();     // drawer opens every time

        yield return new WaitForSeconds(holdTime);

        // 3. Snaps back up
        while (currentAngle > minAngle)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, minAngle, returnSpeed * Time.deltaTime);
            ApplyAngle();
            yield return null;
        }

        animating = false;
    }

    private void ApplyAngle()
    {
        Quaternion rot = Quaternion.AngleAxis(currentAngle, worldAxis);
        transform.position = hingePoint + rot * (closedPos - hingePoint);
        transform.rotation = rot * closedRot;
    }

    // Puts the lever back up (for resetting the task)
    public void ResetLever()
    {
        StopAllCoroutines();
        animating = false;
        hand = null;
        currentAngle = minAngle;
        ApplyAngle();
    }

    // Yellow dot = hinge point, cyan line = rotation axis
    private void OnDrawGizmosSelected()
    {
        Vector3 p = Application.isPlaying ? hingePoint : transform.TransformPoint(hingeLocal);
        Vector3 axis = transform.TransformDirection(rotationAxis.normalized);
        if (invert) axis = -axis;

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(p, 0.01f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(p - axis * 0.1f, p + axis * 0.1f);
    }
}