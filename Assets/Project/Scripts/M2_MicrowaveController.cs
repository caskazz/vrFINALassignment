using System.Collections;
using UnityEngine;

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
    public float cookTime = 3f;      // material changes + microwave sound
    public float waitTime = 3f;      // wait before the "prepared" sound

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

        // 1. Objects disappear and the cake spawns right away
        if (contents != null)
            contents.Cook();

        // 2. Door material changes + microwave sound
        if (doorRenderer != null && cookingMaterial != null)
            doorRenderer.material = cookingMaterial;

        if (microwaveSound != null)
        {
            audioSource.clip = microwaveSound;
            audioSource.loop = false;
            audioSource.Play();
        }

        yield return new WaitForSeconds(cookTime);

        // 3. Material goes back
        if (doorRenderer != null)
            doorRenderer.material = originalMaterial;
        audioSource.Stop();

        // 4. Wait, then "prepared" sound
        yield return new WaitForSeconds(waitTime);

        if (preparedSound != null)
            audioSource.PlayOneShot(preparedSound);

        // 5. Door unlocked, button ready again
        if (door != null) door.Unlock();
        if (button != null) button.busy = false;
        cooking = false;
    }
}