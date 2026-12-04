using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(AudioSource))]
public class M2_MicrowaveButton : MonoBehaviour
{
    [Header("References")]
    public M2_DoorHandle door;
    public M2_MicrowaveContents contents;

    [Header("Press animation")]
    [Tooltip("Local direction the button moves when pressed")]
    public Vector3 pressDirection = new Vector3(0, 0, 1);
    public float pressDistance = 0.01f;
    public float pressTime = 0.1f;

    [Header("Sound")]
    public AudioClip errorSound;

    [Header("Events")]
    [Tooltip("Called when the door is closed, the microwave is not empty, and the button is pressed")]
    public UnityEvent onPressed;

    [HideInInspector] public bool busy; // set by the controller while the microwave is working

    private AudioSource audioSource;
    private Vector3 startLocalPos;
    private bool animating;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        startLocalPos = transform.localPosition;
    }

    private bool IsPlayerHand(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player")) return true;
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // All other collisions are ignored
        if (!IsPlayerHand(other)) return;
        if (animating || busy) return;

        // The button always moves
        StartCoroutine(PressRoutine());

        // Door open: error sound only
        if (door == null || !door.IsClosed)
        {
            PlayError();
            return;
        }

        // Nothing inside: error sound only
        if (contents == null || contents.Count() == 0)
        {
            PlayError();
            return;
        }

        // Door closed and something inside: start the microwave
        onPressed.Invoke();
    }

    private void PlayError()
    {
        if (errorSound != null) audioSource.PlayOneShot(errorSound);
    }

    private IEnumerator PressRoutine()
    {
        animating = true;
        Vector3 pressedPos = startLocalPos + pressDirection.normalized * pressDistance;

        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(startLocalPos, pressedPos, t / pressTime);
            yield return null;
        }
        transform.localPosition = pressedPos;

        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(pressedPos, startLocalPos, t / pressTime);
            yield return null;
        }
        transform.localPosition = startLocalPos;

        animating = false;
    }
}