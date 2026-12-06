// M1_CoffeeButton: pressed by the hand (tag Player). Starts or stops the pour if the plug is connected, otherwise plays an error sound. After the pour time, a cup on the platform gets coffee and a complete sound, any other object gets an error sound.
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class M1_CoffeeButton : MonoBehaviour
{
    public M1_PlugConnection plug;
    public M1_CupPlatform platform;
    public GameObject liquid;
    public GameObject coffeePrefab;
    public Vector3 coffeeOffset = new Vector3(0, 0.05f, 0);
    public Renderer lightRenderer;
    public Material grey, green;
    public Vector3 pushOffset = new Vector3(0, 0, 0);
    public float duration = 3f;
    public float pressTime = 0.2f;

    public AudioSource clickSource;
    public AudioSource pourSource;
    public AudioSource errorSource;
    public AudioSource completeSource;

    [Header("Events")]
    public UnityEvent onCoffeeMade;

    bool pressing, pouring;
    Coroutine pourRoutine;
    Vector3 buttonStart;

    void Start()
    {
        buttonStart = transform.localPosition;
        liquid.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (pressing || !other.CompareTag("Player")) return;

        StartCoroutine(PressButton());

        if (!plug.IsPlugged)
        {
            errorSource.Play();
            return;
        }

        clickSource.Play();

        if (pouring) StopPour();
        else pourRoutine = StartCoroutine(Pour());
    }

    bool AddCoffee()
    {
        if (!platform.HasCup) return false;

        Transform cup = platform.Current.transform;
        if (cup.Find("CoffeeInCup") != null) return false;

        GameObject coffee = Instantiate(coffeePrefab, cup);
        coffee.name = "CoffeeInCup";
        coffee.transform.localPosition = coffeeOffset;
        return true;
    }

    IEnumerator Pour()
    {
        pouring = true;
        lightRenderer.material = green;
        liquid.SetActive(true);
        pourSource.Play();

        yield return new WaitForSeconds(duration);

        bool made = false;

        if (platform.HasCup)
        {
            made = AddCoffee();
            if (made) completeSource.Play();
        }
        else if (platform.HasObject)
        {
            errorSource.Play();
        }

        StopPour();

        if (made) onCoffeeMade.Invoke();
    }

    void StopPour()
    {
        if (pourRoutine != null) StopCoroutine(pourRoutine);
        pourRoutine = null;
        pouring = false;
        pourSource.Stop();
        liquid.SetActive(false);
        lightRenderer.material = grey;
    }

    IEnumerator PressButton()
    {
        pressing = true;
        Vector3 pressed = buttonStart + pushOffset;

        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(buttonStart, pressed, Mathf.SmoothStep(0, 1, t / pressTime));
            yield return null;
        }
        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(pressed, buttonStart, Mathf.SmoothStep(0, 1, t / pressTime));
            yield return null;
        }
        transform.localPosition = buttonStart;
        pressing = false;
    }

    public void ResetButton()
    {
        StopAllCoroutines();
        pourRoutine = null;
        pressing = false;
        transform.localPosition = buttonStart;
        StopPour();
    }
}