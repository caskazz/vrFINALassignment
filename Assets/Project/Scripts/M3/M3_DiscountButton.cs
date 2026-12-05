// Is pressed by the hand (with a tag Player). Selects a discount on the register, with a click or error sound.
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M3_DiscountButton : MonoBehaviour
{
    [Header("References")]
    public M3_CashRegister register;

    [Header("Discount")]
    public float percent = 10f;
    public string discountName = "Discount 10%";

    [Header("Sounds")]
    public AudioClip clickSound;
    public AudioClip errorSound;

    [Header("Press animation")]
    public Vector3 pressDirection = new Vector3(0, 0, 1);
    public float pressDistance = 0.01f;
    public float pressTime = 0.1f;

    private AudioSource audioSource;
    private Vector3 startLocalPos;
    private bool animating;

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
        if (animating) return;

        StartCoroutine(PressRoutine());

        bool accepted = register != null && register.SelectDiscount(percent, discountName);

        AudioClip clip = accepted ? clickSound : errorSound;
        if (clip != null) audioSource.PlayOneShot(clip);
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