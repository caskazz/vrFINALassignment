// State machine of the cash register moment (Scan, Lever, Money, Drawer, Complete). Listens to events and resets the whole scene.
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class M3_SequenceController : MonoBehaviour
{
    public enum Step
    {
        WaitingForScan,
        WaitingForLever,
        WaitingForMoney,
        WaitingForDrawerClose,
        Complete
    }

    [Header("References")]
    public M3_CashRegister register;
    public M3_Lever lever;
    public M3_CashDrawer drawer;
    public M3_DrawerMoneyZone moneyZone;

    [Header("Reset")]
    public Rigidbody[] products;
    public string moneyTag = "Money";

    [Header("Settings")]
    public float restartDelay = 2f;

    [Header("Optional")]
    public TMP_Text stepText;

    [Header("Events")]
    public UnityEvent onTaskComplete;

    public Step Current { get; private set; } = Step.WaitingForScan;

    private Vector3[] startPositions;
    private Quaternion[] startRotations;

    private void Awake()
    {
        startPositions = new Vector3[products.Length];
        startRotations = new Quaternion[products.Length];
        for (int i = 0; i < products.Length; i++)
        {
            if (products[i] == null) continue;
            startPositions[i] = products[i].transform.position;
            startRotations[i] = products[i].transform.rotation;
        }
    }

    private void OnEnable()
    {
        if (register != null) register.onItemScanned.AddListener(OnItemScanned);
        if (lever != null) lever.onCheckout.AddListener(OnCheckout);
        if (moneyZone != null) moneyZone.onMoneyPut.AddListener(OnMoneyPut);
        if (drawer != null) drawer.onClosedWithMoney.AddListener(OnTaskComplete);
    }

    private void OnDisable()
    {
        if (register != null) register.onItemScanned.RemoveListener(OnItemScanned);
        if (lever != null) lever.onCheckout.RemoveListener(OnCheckout);
        if (moneyZone != null) moneyZone.onMoneyPut.RemoveListener(OnMoneyPut);
        if (drawer != null) drawer.onClosedWithMoney.RemoveListener(OnTaskComplete);
    }

    private void Start()
    {
        SetStep(Step.WaitingForScan);
    }

    private void OnItemScanned()
    {
        if (Current == Step.WaitingForScan)
            SetStep(Step.WaitingForLever);
    }

    private void OnCheckout()
    {
        if (Current == Step.WaitingForLever)
            SetStep(Step.WaitingForMoney);
    }

    private void OnMoneyPut()
    {
        if (Current == Step.WaitingForMoney || Current == Step.WaitingForDrawerClose)
            SetStep(Step.WaitingForDrawerClose);
    }

    private void OnTaskComplete()
    {
        if (Current != Step.WaitingForDrawerClose) return;

        SetStep(Step.Complete);
        onTaskComplete.Invoke();
        Invoke(nameof(NextOrder), restartDelay);
    }

    private void NextOrder()
    {
        if (Current == Step.Complete)
            SetStep(Step.WaitingForScan);
    }

    private void SetStep(Step step)
    {
        Current = step;
        if (stepText != null) stepText.text = step.ToString();
    }

    public void ResetAll()
    {
        CancelInvoke();

        if (lever != null) lever.ResetLever();
        if (drawer != null) drawer.ResetDrawer();
        if (moneyZone != null) moneyZone.ClearMoney();
        if (register != null) register.ResetRegister();

        foreach (GameObject money in GameObject.FindGameObjectsWithTag(moneyTag))
            Destroy(money);

        for (int i = 0; i < products.Length; i++)
        {
            if (products[i] == null) continue;
            products[i].linearVelocity = Vector3.zero;
            products[i].angularVelocity = Vector3.zero;
            products[i].transform.SetPositionAndRotation(startPositions[i], startRotations[i]);
        }

        SetStep(Step.WaitingForScan);
    }
}