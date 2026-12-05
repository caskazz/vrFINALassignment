using System.Collections;
using UnityEngine;

public class M1_CupDrink : MonoBehaviour
{
    public Transform head;
    public AudioSource drinkSource;
    public AudioSource completeSource;
    public GameObject taskCompletePrefab;
    public float tiltAngle = 90f;
    public float mouthDistance = 0.35f;
    public float completeDelay = 2f;

    void Update()
    {
        Transform coffee = transform.Find("CoffeeInCup");
        if (coffee == null) return;
        if (Vector3.Angle(transform.up, Vector3.up) < tiltAngle) return;

        Destroy(coffee.gameObject);
        if (drinkSource != null) drinkSource.Play();

        if (head != null && Vector3.Distance(transform.position, head.position) < mouthDistance)
            StartCoroutine(CompleteTask());
    }

    IEnumerator CompleteTask()
    {
        yield return new WaitForSeconds(completeDelay);

        if (taskCompletePrefab != null)
            Instantiate(taskCompletePrefab);

        if (completeSource != null) completeSource.Play();
    }
}