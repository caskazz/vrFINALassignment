// State machine of the coffee moment (Set up, Make coffee, Drink, Complete).
// Works with any number of cups. Listens to events, shows Complete on the UI,
// and resets the whole scene, returning every grabbable object to its start position and emptying the platform.
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class M1_SequenceController : MonoBehaviour
{
    public enum Step
    {
        WaitingForSetup,
        WaitingForCoffee,
        WaitingForDrink,
        Complete
    }

    [Header("References")]
    public M1_PlugConnection plug;
    public M1_CupPlatform platform;
    public M1_CoffeeButton button;
    public M1_CupDrink[] cups;

    [Header("Reset")]
    public float settleTime = 0.2f;

    [Header("Settings")]
    public float restartDelay = 2f;

    [Header("Optional")]
    public TMP_Text stepText;

    [Header("Events")]
    public UnityEvent onTaskComplete;

    public Step Current { get; private set; } = Step.WaitingForSetup;

    private class StartState
    {
        public XRGrabInteractable grab;
        public Rigidbody rb;
        public Vector3 pos;
        public Quaternion rot;
        public bool kinematic;
        public RigidbodyConstraints constraints;
        public Collider[] colliders;
        public bool[] colliderEnabled;
    }

    private readonly List<StartState> states = new List<StartState>();

    private void Awake()
    {
        foreach (XRGrabInteractable grab in FindObjectsByType<XRGrabInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Rigidbody rb = grab.GetComponent<Rigidbody>();
            Collider[] cols = grab.GetComponentsInChildren<Collider>(true);
            bool[] enabledStates = new bool[cols.Length];
            for (int i = 0; i < cols.Length; i++)
                enabledStates[i] = cols[i].enabled;

            states.Add(new StartState
            {
                grab = grab,
                rb = rb,
                pos = grab.transform.position,
                rot = grab.transform.rotation,
                kinematic = rb != null && rb.isKinematic,
                constraints = rb != null ? rb.constraints : RigidbodyConstraints.None,
                colliders = cols,
                colliderEnabled = enabledStates
            });
        }
    }

    private void OnEnable()
    {
        if (plug != null) plug.onPlugged.AddListener(OnSetupChanged);
        if (platform != null) platform.onCupPlaced.AddListener(OnSetupChanged);
        if (button != null) button.onCoffeeMade.AddListener(OnCoffeeMade);

        foreach (M1_CupDrink cup in cups)
        {
            if (cup == null) continue;
            cup.onCompleted.AddListener(OnCompleted);
            cup.onPouredOut.AddListener(OnPouredOut);
        }
    }

    private void OnDisable()
    {
        if (plug != null) plug.onPlugged.RemoveListener(OnSetupChanged);
        if (platform != null) platform.onCupPlaced.RemoveListener(OnSetupChanged);
        if (button != null) button.onCoffeeMade.RemoveListener(OnCoffeeMade);

        foreach (M1_CupDrink cup in cups)
        {
            if (cup == null) continue;
            cup.onCompleted.RemoveListener(OnCompleted);
            cup.onPouredOut.RemoveListener(OnPouredOut);
        }
    }

    private void Start()
    {
        SetStep(Step.WaitingForSetup);
    }

    private bool SetupDone => plug != null && platform != null && plug.IsPlugged && platform.HasCup;

    private void OnSetupChanged()
    {
        if (Current == Step.WaitingForSetup && SetupDone)
            SetStep(Step.WaitingForCoffee);
    }

    private void OnCoffeeMade()
    {
        if (Current == Step.WaitingForSetup || Current == Step.WaitingForCoffee)
            SetStep(Step.WaitingForDrink);
    }

    private void OnPouredOut()
    {
        if (Current == Step.WaitingForDrink)
            SetStep(Step.WaitingForCoffee);
    }

    private void OnCompleted()
    {
        if (Current != Step.WaitingForDrink) return;

        SetStep(Step.Complete);
        onTaskComplete.Invoke();
        Invoke(nameof(NextOrder), restartDelay);
    }

    private void NextOrder()
    {
        if (Current != Step.Complete) return;

        SetStep(SetupDone ? Step.WaitingForCoffee : Step.WaitingForSetup);
    }

    private void SetStep(Step step)
    {
        Current = step;
        if (stepText != null) stepText.text = step.ToString();
    }

    public void ResetAll()
    {
        CancelInvoke();
        StopAllCoroutines();
        RestoreColliders();

        if (platform != null)
        {
            platform.Pause();
            platform.ResetPlatform();
        }
        if (plug != null) plug.ResetPlug();
        if (button != null) button.ResetButton();

        foreach (M1_CupDrink cup in cups)
            if (cup != null) cup.ResetCup();

        SetStep(Step.WaitingForSetup);

        StartCoroutine(ReturnObjects());
    }

    private void Freeze(Rigidbody rb)
    {
        if (rb == null) return;

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
    }

    private void RestoreColliders()
    {
        foreach (StartState s in states)
        {
            for (int i = 0; i < s.colliders.Length; i++)
                if (s.colliders[i] != null) s.colliders[i].enabled = s.colliderEnabled[i];
        }
    }

    private IEnumerator ReturnObjects()
    {
        foreach (StartState s in states)
        {
            if (s.grab == null) continue;

            if (s.grab.isSelected && s.grab.interactionManager != null)
                s.grab.interactionManager.SelectExit(s.grab.firstInteractorSelecting, s.grab);

            Freeze(s.rb);

            foreach (Collider c in s.colliders)
                if (c != null) c.enabled = false;
        }

        yield return null;
        yield return new WaitForFixedUpdate();

        foreach (StartState s in states)
        {
            if (s.grab == null) continue;

            Freeze(s.rb);
            if (s.rb != null) s.rb.constraints = s.constraints;
            s.grab.transform.SetPositionAndRotation(s.pos, s.rot);
        }
        Physics.SyncTransforms();

        yield return new WaitForSeconds(settleTime);

        RestoreColliders();

        foreach (StartState s in states)
        {
            if (s.rb == null) continue;

            s.rb.isKinematic = s.kinematic;
            if (!s.rb.isKinematic)
            {
                s.rb.linearVelocity = Vector3.zero;
                s.rb.angularVelocity = Vector3.zero;
            }
        }

        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        if (platform != null) platform.Resume();
    }
}