// Cash drawer slides out when opened, closes with a hand push, and completes the task when it closes with new money inside.
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(AudioSource))]
public class M3_CashDrawer : MonoBehaviour
{
    [Header("References")]
    public M3_DrawerMoneyZone moneyZone;
    public M3_CashRegister register;

    [Header("Movement")]
    public Vector3 openDirection = new Vector3(0, 0, 1);
    public float openDistance = 0.2f;
    public float openTime = 0.5f;
    public float closeTime = 0.15f;

    [Header("Sounds")]
    public AudioClip openSound;
    public AudioClip closeSound;
    public AudioClip errorSound;
    public AudioClip completeSound;

    [Header("Events")]
    public UnityEvent onOpened;
    public UnityEvent onClosedWithMoney;

    public bool IsOpen { get; private set; }
    public bool IsMoving { get; private set; }

    private AudioSource audioSource;
    private Vector3 closedLocalPos;
    private int snapsAtOpen;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        closedLocalPos = transform.localPosition;
    }

    private bool HasNewMoney =>
        moneyZone != null && moneyZone.HasMoney && moneyZone.TotalSnaps > snapsAtOpen;

    public void Open()
    {
        if (register != null && register.CheckedOut && moneyZone != null)
            snapsAtOpen = moneyZone.TotalSnaps;

        if (IsOpen || IsMoving) return;
        if (openSound != null) audioSource.PlayOneShot(openSound);
        StartCoroutine(MoveRoutine(closedLocalPos + openDirection.normalized * openDistance, true, openTime, false));
    }

    public void TryCloseByHand()
    {
        if (!IsOpen || IsMoving) return;

        bool orderWaiting = register != null && register.CheckedOut;

        if (orderWaiting && !HasNewMoney)
        {
            if (errorSound != null) audioSource.PlayOneShot(errorSound);
            return;
        }

        Close();
    }

    public void Close()
    {
        if (!IsOpen || IsMoving) return;

        bool orderDone = register == null || register.CheckedOut;
        bool taskDone = orderDone && HasNewMoney;

        if (closeSound != null) audioSource.PlayOneShot(closeSound);
        StartCoroutine(MoveRoutine(closedLocalPos, false, closeTime, taskDone));
    }

    private IEnumerator MoveRoutine(Vector3 target, bool opening, float time, bool taskDone)
    {
        IsMoving = true;
        Vector3 start = transform.localPosition;

        for (float t = 0; t < time; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(start, target, t / time);
            yield return null;
        }
        transform.localPosition = target;

        IsOpen = opening;
        IsMoving = false;

        if (opening) onOpened.Invoke();
        if (taskDone) CompleteTask();
    }

    private void CompleteTask()
    {
        if (completeSound != null) audioSource.PlayOneShot(completeSound);

        if (register != null) register.ResetRegister();

        onClosedWithMoney.Invoke();
    }

    public void ResetDrawer()
    {
        StopAllCoroutines();
        transform.localPosition = closedLocalPos;
        IsOpen = false;
        IsMoving = false;
        snapsAtOpen = 0;
    }
}