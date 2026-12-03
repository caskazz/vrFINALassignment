using System.Collections;
using UnityEngine;

public class CupDrink : MonoBehaviour
{
    public Transform head;
    public AudioSource drinkSource;
    public AudioSource completeSource;
    public GameObject taskCompleteUI;
    public float tiltAngle = 90f;
    public float mouthDistance = 0.35f;
    public float completeDelay = 2f;

    void Update()
    {
        Transform coffee = transform.Find("CoffeeInCup");
        if (coffee == null) return;
        if (Vector3.Angle(transform.up, Vector3.up) < tiltAngle) return;

        Destroy(coffee.gameObject);

        if (Vector3.Distance(transform.position, head.position) < mouthDistance)
            StartCoroutine(Drink());
    }

    IEnumerator Drink()
    {
        drinkSource.Play();
        yield return new WaitForSeconds(completeDelay);
        taskCompleteUI.SetActive(true);
        completeSource.Play();
    }
}