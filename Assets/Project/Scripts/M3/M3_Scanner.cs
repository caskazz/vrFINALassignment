// Scans any object with a Rigidbody (except ignored tags), adds it to the register, beeps and changes the material of the indicator parts.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class M3_Scanner : MonoBehaviour
{
    [Header("References")]
    public M3_CashRegister register;

    [Header("Scan indicator (material change)")]
    public Renderer[] indicatorParts;
    public Material scanMaterial;

    [Header("Sound")]
    public AudioClip beepSound;

    [Header("Settings")]
    public string[] ignoredTags = { "Money", "Player" };
    public float rescanDelay = 1f;
    public float lightTime = 0.5f;

    private AudioSource audioSource;
    private Material[] originalMaterials;
    private readonly Dictionary<GameObject, float> lastScanTime = new Dictionary<GameObject, float>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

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
        if (other.attachedRigidbody == null) return;

        GameObject item = other.attachedRigidbody.gameObject;
        if (IsIgnored(item, other)) return;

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