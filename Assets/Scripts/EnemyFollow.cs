using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public enum EnemyMovementType
    {
        Flying,
        Grounded
    }

    [Header("Enemy Type")]
    [SerializeField] private EnemyMovementType movementType = EnemyMovementType.Flying;

    [Header("Target & Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float stoppingDistance = 0.1f;
    [SerializeField] private bool onlyChaseWhenInRange = true;
    [SerializeField] private bool lockZAxis = true;

    [Header("Visual Facing (Optional)")]
    [SerializeField] private Transform visualTransform;
    [SerializeField] private float turnSpeed = 10f;

    private Transform playerTransform;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void FixedUpdate()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            if (playerTransform == null) return;
        }

        Vector3 targetPos = playerTransform.position;
        if (lockZAxis)
        {
            targetPos.z = transform.position.z;
        }

        Vector3 offset = targetPos - transform.position;
        float distance = movementType == EnemyMovementType.Grounded
            ? Mathf.Abs(offset.x)
            : offset.magnitude;

        if (onlyChaseWhenInRange && distance > detectionRange)
        {
            StopHorizontalMovement();
            return;
        }

        if (distance <= stoppingDistance)
        {
            StopHorizontalMovement();
            return;
        }

        if (movementType == EnemyMovementType.Flying)
        {
            MoveFlying(offset.normalized);
        }
        else
        {
            MoveGrounded(Mathf.Sign(offset.x));
        }

        UpdateVisualFacing(offset.x);
    }

    private void MoveFlying(Vector3 direction)
    {
        if (rb != null)
        {
            Vector3 nextPos = rb.position + direction * (moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(nextPos);
        }
        else
        {
            transform.position += direction * (moveSpeed * Time.fixedDeltaTime);
        }
    }

    private void MoveGrounded(float horizontalDir)
    {
        if (rb != null && !rb.isKinematic)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = horizontalDir * moveSpeed;
            rb.linearVelocity = vel;
        }
        else if (rb != null && rb.isKinematic)
        {
            Vector3 step = new Vector3(horizontalDir * moveSpeed * Time.fixedDeltaTime, 0f, 0f);
            rb.MovePosition(rb.position + step);
        }
        else
        {
            transform.position += new Vector3(horizontalDir * moveSpeed * Time.fixedDeltaTime, 0f, 0f);
        }
    }

    private void StopHorizontalMovement()
    {
        if (rb != null && !rb.isKinematic)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = 0f;
            if (movementType == EnemyMovementType.Flying)
            {
                vel.y = 0f;
            }
            rb.linearVelocity = vel;
        }
    }

    private void UpdateVisualFacing(float horizontalDir)
    {
        if (visualTransform == null || Mathf.Abs(horizontalDir) <= 0.05f) return;

        float targetY = horizontalDir > 0f ? 90f : -90f;
        Quaternion targetRot = Quaternion.Euler(0f, targetY, 0f);
        visualTransform.localRotation = Quaternion.Slerp(
            visualTransform.localRotation,
            targetRot,
            turnSpeed * Time.fixedDeltaTime
        );
    }
}