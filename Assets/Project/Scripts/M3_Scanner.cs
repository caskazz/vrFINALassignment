using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M3_Scanner : MonoBehaviour
{
    [Header("References")]
    public M3_CashRegister register;

    [Header("Scan indicator (material change)")]
    [Tooltip("Parts of the register/scanner that change material when scanning")]
    public Renderer[] indicatorParts;
    [Tooltip("Red material shown while scanning")]
    public Material scanMaterial;

    [Header("Sound")]
    public AudioClip beepSound;

    [Header("Settings")]
    [Tooltip("Objects with these tags are never scanned")]
    public string[] ignoredTags = { "Money", "Player" };

    [Tooltip("Same object can be scanned again after this many seconds")]
    public float rescanDelay = 1f;
    public float lightTime = 0.5f;

    private AudioSource audioSource;
    private Material[] originalMaterials;
    private readonly Dictionary<GameObject, float> lastScanTime = new Dictionary<GameObject, float>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Remember the original material of every part
        originalMaterials = new Material[indicatorParts.Length];
        for (int i = 0; i < indicatorParts.Length; i++)
        {
            if (indicatorParts[i] != null)
                originalMaterials[i] = indicatorParts[i].sharedMaterial;
        }
    }

    private bool IsIgnored(GameObject item, Collider other)
    {
        foreach (string t in ignoredTags)
        {
            if (item.CompareTag(t) || other.CompareTag(t)) return true;
        }
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only objects with a Rigidbody can be scanned
        if (other.attachedRigidbody == null) return;

        GameObject item = other.attachedRigidbody.gameObject;
        if (IsIgnored(item, other)) return;

        // Stops double scans when an object has several colliders
        if (lastScanTime.TryGetValue(item, out float last) && Time.time - last < rescanDelay)
            return;

        lastScanTime[item] = Time.time;
        Scan(item);
    }

    private void Scan(GameObject item)
    {
        if (register != null) register.AddItem(item);
        if (beepSound != null) audioSource.PlayOneShot(beepSound);

        StopAllCoroutines();
        StartCoroutine(IndicatorRoutine());
    }

    private IEnumerator IndicatorRoutine()
    {
        SetMaterials(true);
        yield return new WaitForSeconds(lightTime);
        SetMaterials(false);
    }

    private void SetMaterials(bool scanning)
    {
        for (int i = 0; i < indicatorParts.Length; i++)
        {
            if (indicatorParts[i] == null) continue;

            if (scanning && scanMaterial != null)
                indicatorParts[i].sharedMaterial = scanMaterial;
            else
                indicatorParts[i].sharedMaterial = originalMaterials[i];
        }
    }

    private void OnDisable()
    {
        if (originalMaterials != null) SetMaterials(false);
    }
}