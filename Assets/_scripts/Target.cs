using UnityEngine;
using System.Collections;

public class Target : MonoBehaviour
{
    [Header("Hit Shrink Settings")]
    public float shrinkDuration = 0.3f;

    public System.Action onDestroyed;

    private bool isHit = false;

    public AudioSource confirmSound;

    public void Hit()
    {
        if (isHit) return;
        isHit = true;

        TargetMover mover = GetComponent<TargetMover>();
        if (mover != null)
        {
            mover.enabled = false;
        }

        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (Collider col in cols)
        {
            col.enabled = false;
        }

        StartCoroutine(ShrinkAndDestroy());

        if (confirmSound != null)
        {
            confirmSound.Play();
        }
    }

    private IEnumerator ShrinkAndDestroy()
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < shrinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / shrinkDuration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        transform.localScale = Vector3.zero;
        onDestroyed?.Invoke();
        Destroy(gameObject);
    }
}