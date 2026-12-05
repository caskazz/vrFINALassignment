// Sequence Controller: state machine of the microwave moment (Load and cook, Cooking, Serve, Complete).
// Listens to events and resets the whole scene.
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class M2_SequenceController : MonoBehaviour
{
    public enum Step
    {
        LoadAndCook,
        Cooking,
        Serve,
        Complete
    }

    [Header("References")]
    public M2_MicrowaveButton button;
    public M2_MicrowaveController microwave;
    public M2_MicrowaveContents contents;
    public M2_DoorHandle door;
    public M2_Plate plate;
    public M2_ServeBell bell;

    [Header("Reset")]
    public Rigidbody[] items;

    [Header("Settings")]
    public float restartDelay = 2f;

    [Header("Optional")]
    public TMP_Text stepText;

    [Header("Events")]
    public UnityEvent onTaskComplete;

    public Step Current { get; private set; } = Step.LoadAndCook;

    private Vector3[] startPositions;
    private Quaternion[] startRotations;

    private void Awake()
    {
        startPositions = new Vector3[items.Length];
        startRotations = new Quaternion[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null) continue;
            startPositions[i] = items[i].transform.position;
            startRotations[i] = items[i].transform.rotation;
        }
    }

    private void OnEnable()
    {
        if (button != null) button.onPressed.AddListener(OnCookStarted);
        if (microwave != null) microwave.onCookingFinished.AddListener(OnCookFinished);
        if (bell != null) bell.onServed.AddListener(OnServed);
    }

    private void OnDisable()
    {
        if (button != null) button.onPressed.RemoveListener(OnCookStarted);
        if (microwave != null) microwave.onCookingFinished.RemoveListener(OnCookFinished);
        if (bell != null) bell.onServed.RemoveListener(OnServed);
    }

    private void Start()
    {
        SetStep(Step.LoadAndCook);
    }

    private void OnCookStarted()
    {
        if (Current == Step.LoadAndCook)
            SetStep(Step.Cooking);
    }

    private void OnCookFinished()
    {
        if (Current == Step.Cooking)
            SetStep(Step.Serve);
    }

    private void OnServed()
    {
        if (Current != Step.Serve) return;

        SetStep(Step.Complete);
        onTaskComplete.Invoke();
        Invoke(nameof(NextOrder), restartDelay);
    }

    private void NextOrder()
    {
        if (Current != Step.Complete) return;

        if (contents != null) contents.DestroyCakes();
        if (plate != null) plate.Clear();
        SetStep(Step.LoadAndCook);
    }

    private void SetStep(Step step)
    {
        Current = step;
        if (stepText != null) stepText.text = step.ToString();
    }

    public void ResetAll()
    {
        CancelInvoke();

        if (door != null) door.ResetDoor();
        if (button != null) button.ResetButton();
        if (microwave != null) microwave.ResetMicrowave();
        if (contents != null) contents.ResetContents();
        if (plate != null) plate.Clear();
        if (bell != null) bell.ResetBell();

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null) continue;
            items[i].gameObject.SetActive(true);
            items[i].linearVelocity = Vector3.zero;
            items[i].angularVelocity = Vector3.zero;
            items[i].transform.SetPositionAndRotation(startPositions[i], startRotations[i]);
        }

        SetStep(Step.LoadAndCook);
    }
}