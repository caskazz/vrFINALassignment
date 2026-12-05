// Controller that runs the cooking. Locks the door, makes the cake, changes the door material with a sound, then plays the prepared sound.
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(AudioSource))]
public class M2_MicrowaveController : MonoBehaviour
{
    [Header("References")]
    public M2_MicrowaveButton button;
    public M2_MicrowaveContents contents;
    public M2_DoorHandle door;

    [Header("Door material")]
    public Renderer doorRenderer;
    public Material cookingMaterial;

    [Header("Sounds")]
    public AudioClip microwaveSound;
    public AudioClip preparedSound;

    [Header("Timing (seconds)")]
    public float cookTime = 3f;
    public float waitTime = 3f;

    [Header("Events")]
    public UnityEvent onCookingFinished;

    private AudioSource audioSource;
    private Material originalMaterial;
    private bool cooking;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (doorRenderer != null)
            originalMaterial = doorRenderer.material;

        if (button != null)
            button.onPressed.AddListener(StartCooking);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onPressed.RemoveListener(StartCooking);
    }

    public void StartCooking()
    {
        if (cooking) return;
        StartCoroutine(CookRoutine());
    }

    private IEnumerator CookRoutine()
    {
        cooking = true;
        if (button != null) button.busy = true;
        if (door != null) door.Lock();

        if (contents != null)
            contents.Cook();

        if (doorRenderer != null && cookingMaterial != null)
            doorRenderer.material = cookingMaterial;

        if (microwaveSound != null)
        {
            audioSource.clip = microwaveSound;
            audioSource.loop = false;
            audioSource.Play();
        }

        yield return new WaitForSeconds(cookTime);

        if (doorRenderer != null)
            doorRenderer.material = originalMaterial;
        audioSource.Stop();

        yield return new WaitForSeconds(waitTime);

        if (preparedSound != null)
            audioSource.PlayOneShot(preparedSound);

        if (door != null) door.Unlock();
        if (button != null) button.busy = false;
        cooking = false;

        onCookingFinished.Invoke();
    }

    public void ResetMicrowave()
    {
        StopAllCoroutines();
        audioSource.Stop();

        if (doorRenderer != null)
            doorRenderer.material = originalMaterial;

        if (door != null) door.Unlock();
        if (button != null) button.busy = false;
        cooking = false;
    }
}