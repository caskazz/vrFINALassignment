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
    [Tooltip("Local direction the drawer slides out")]
    public Vector3 openDirection = new Vector3(0, 0, 1);
    public float openDistance = 0.2f;
    public float openTime = 0.5f;
    [Tooltip("Closing is faster, it snaps back")]
    public float closeTime = 0.15f;

    [Header("Sounds")]
    public AudioClip openSound;
    public AudioClip closeSound;
    public AudioClip errorSound;

    [Header("Task complete")]
    public AudioClip completeSound;
    public GameObject completePrefab;
    public Transform completeSpawnPoint;

    [Header("Events")]
    [Tooltip("Called every time the task is complete")]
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

    // Money put in during the current order (old money in the drawer does not count)
    private bool HasNewMoney =>
        moneyZone != null && moneyZone.HasMoney && moneyZone.TotalSnaps > snapsAtOpen;

    // Connect this to the lever's On Pulled Down event
    public void Open()
    {
        // A new order starts here: only money put in from now on counts
        if (register != null && register.CheckedOut && moneyZone != null)
            snapsAtOpen = moneyZone.TotalSnaps;

        if (IsOpen || IsMoving) return;
        if (openSound != null) audioSource.PlayOneShot(openSound);
        StartCoroutine(MoveRoutine(closedLocalPos + openDirection.normalized * openDistance, true, openTime, false));
    }

    // Called by the push zone when a hand touches it
    public void TryCloseByHand()
    {
        if (!IsOpen || IsMoving) return;

        // An order is waiting for its money: no new money = error, the drawer stays open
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

        if (taskDone) CompleteTask();
    }

    private void CompleteTask()
    {
        if (completeSound != null) audioSource.PlayOneShot(completeSound);

        if (completePrefab != null)
        {
            Transform point = completeSpawnPoint != null ? completeSpawnPoint : transform;
            Instantiate(completePrefab, point.position, point.rotation);
        }

        // Clears the register UI and makes it ready for the next order
        if (register != null) register.ResetRegister();

        onClosedWithMoney.Invoke();
    }

    [ContextMenu("Test Open")]
    private void TestOpen() => Open();

    [ContextMenu("Test Close")]
    private void TestClose() => Close();
}