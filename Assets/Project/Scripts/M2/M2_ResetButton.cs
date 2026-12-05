// M2_ResetButton: a button pressed by the hand (tag Player) that resets the whole moment. It reads the hand once, and re-arms only after the hand has left.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M2_ResetButton : MonoBehaviour
{
    public M2_SequenceController controller;

    [Header("Feedback")]
    public AudioClip clickSound;

    [Header("Press animation")]
    public Vector3 pressDirection = new Vector3(0, 0, 1);
    public float pressDistance = 0.01f;
    public float pressTime = 0.1f;

    [Header("Settings")]
    public float cooldown = 1f;

    private AudioSource audioSource;
    private Vector3 startLocalPos;
    private bool locked;
    private float lastPressTime = -999f;
    private readonly HashSet<Collider> handColliders = new HashSet<Collider>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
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
        if (!IsPlayerHand(other)) return;

        handColliders.Add(other);

        if (locked) return;
        if (Time.time - lastPressTime < cooldown) return;

        locked = true;
        lastPressTime = Time.time;

        StartCoroutine(PressRoutine());
        if (clickSound != null) audioSource.PlayOneShot(clickSound);
        if (controller != null) controller.ResetAll();
    }

    private void OnTriggerExit(Collider other)
    {
        handColliders.Remove(other);
        handColliders.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        if (handColliders.Count == 0)
            locked = false;
    }

    private IEnumerator PressRoutine()
    {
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
    }

    private void OnDisable()
    {
        handColliders.Clear();
        locked = false;
        transform.localPosition = startLocalPos;
    }
}