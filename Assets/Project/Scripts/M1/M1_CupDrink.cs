// when the cup with coffee is tilted near the head, the coffee is drunk and the task completes after a short delay.
// Tilted anywhere else, the coffee is spilt: the drink sound plays first, then the error sound.
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class M1_CupDrink : MonoBehaviour
{
    public Transform head;
    public AudioSource drinkSource;
    public AudioSource errorSource;
    public AudioSource completeSource;
    public float tiltAngle = 90f;
    public float mouthDistance = 0.35f;
    public float completeDelay = 2f;

    [Header("Events")]
    public UnityEvent onCompleted;
    public UnityEvent onPouredOut;

    void Update()
    {
        Transform coffee = transform.Find("CoffeeInCup");
        if (coffee == null) return;
        if (Vector3.Angle(transform.up, Vector3.up) < tiltAngle) return;

        Destroy(coffee.gameObject);

        bool atMouth = head != null && Vector3.Distance(transform.position, head.position) < mouthDistance;

        if (atMouth)
        {
            if (drinkSource != null) drinkSource.Play();
            StartCoroutine(CompleteTask());
        }
        else
        {
            StartCoroutine(SpillRoutine());
            onPouredOut.Invoke();
        }
    }

    IEnumerator SpillRoutine()
    {
        if (drinkSource != null)
        {
            drinkSource.Play();

            if (drinkSource.clip != null)
                yield return new WaitForSeconds(drinkSource.clip.length / Mathf.Max(0.1f, Mathf.Abs(drinkSource.pitch)));
        }

        if (errorSource != null) errorSource.Play();
    }

    IEnumerator CompleteTask()
    {
        yield return new WaitForSeconds(completeDelay);

        if (completeSource != null) completeSource.Play();

        onCompleted.Invoke();
    }

    public void ResetCup()
    {
        StopAllCoroutines();

        Transform coffee = transform.Find("CoffeeInCup");
        if (coffee != null) Destroy(coffee.gameObject);
    }
}