// Grab and pull it a little, then it drops to 90 degrees by itself and snaps back up.
// Opens the drawer, and checks out the register if items were scanned.
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(AudioSource))]
public class M3_Lever : MonoBehaviour
{
    [Header("References")]
    [SerializeField] XRGrabInteractable handle;
    [SerializeField] Transform handleAnchor;
    public M3_CashRegister register;

    [Header("Rotation")]
    [SerializeField] Vector3 hingeLocal = Vector3.zero;
    public Vector3 rotationAxis = Vector3.right;
    public float minAngle = 0f;
    public float maxAngle = 90f;
    public bool invert = false;

    [Header("Pull")]
    public float triggerAngle = 20f;
    public float pullSpeed = 270f;
    public float holdTime = 0.3f;
    public float returnSpeed = 180f;

    [Header("Sound")]
    public AudioClip pullSound;

    [Header("Events")]
    public UnityEvent onPulledDown;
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

            if (currentAngle >= triggerAngle)
            {
                StartCoroutine(PullRoutine());
                return;
            }
        }
        else
        {
            currentAngle = Mathf.MoveTowards(currentAngle, minAngle, returnSpeed * Time.deltaTime);
        }

        ApplyAngle();
    }

    private void LateUpdate()
    {
        if (handleAnchor != null)
        {
            handle.transform.SetPositionAndRotation(handleAnchor.position, handleAnchor.rotation);
        }
    }

    private IEnumerator PullRoutine()
    {
        animating = true;

        bool hasOrder = register != null && register.ItemCount > 0 && !register.CheckedOut;

        hand = null;
        if (handle.interactionManager != null)
            handle.interactionManager.CancelInteractableSelection((IXRSelectInteractable)handle);

        while (currentAngle < maxAngle)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, maxAngle, pullSpeed * Time.deltaTime);
            ApplyAngle();
            yield return null;
        }

        if (pullSound != null) audioSource.PlayOneShot(pullSound);

        if (hasOrder)
        {
            register.Checkout();
            onCheckout.Invoke();
        }

        onPulledDown.Invoke();

        yield return new WaitForSeconds(holdTime);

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

    public void ResetLever()
    {
        StopAllCoroutines();
        animating = false;
        hand = null;
        currentAngle = minAngle;
        ApplyAngle();
    }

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