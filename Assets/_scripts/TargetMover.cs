using UnityEngine;

public class TargetMover : MonoBehaviour
{
    public enum MoveAxis { LeftRight, ForwardBack }

    [Header("Movement Settings")]
    public MoveAxis axis = MoveAxis.LeftRight;
    public float moveDistance = 3f; 
    public float moveSpeed = 2f;

    private Vector3 startPosition;
    private Rigidbody rb;

    private void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (rb == null || rb.isKinematic == false) 
        {
            ApplyMovement();
        }
    }
    private void ApplyMovement()
    {
        Vector3 direction = (axis == MoveAxis.LeftRight) ? transform.right : transform.forward;
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance * 2f) - moveDistance;
        Vector3 targetPos = startPosition + direction * offset;

        if (rb != null && rb.isKinematic)
        {
            rb.MovePosition(targetPos);
        }
        else
        {
            transform.position = targetPos;
        }
    }
}