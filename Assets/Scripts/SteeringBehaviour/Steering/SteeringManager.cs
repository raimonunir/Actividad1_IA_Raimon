using UnityEngine;

public class SteeringManager : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)]
    private float maxSpeed = 3f;

    [SerializeField, Min(0f)]
    private float maxAcceleration = 8f;

    [SerializeField, Min(0f)]
    private float rotationSpeed = 360f;

    [Header("Debug")]
    [SerializeField]
    private bool showDebug = true;

    private SteeringBehaviour[] behaviours;

    public float MaxSpeed => maxSpeed;

    public Vector3 Velocity { get; private set; }

    private void Awake()
    {
        behaviours = GetComponents<SteeringBehaviour>();
    }

    private void Update()
    {
        Vector3 desiredVelocity = CombineBehaviours();

        if (showDebug)
        {
            Debug.DrawRay(
                transform.position + Vector3.up * 0.15f,
                desiredVelocity,
                Color.white
            );
        }

        Velocity = Vector3.MoveTowards(
            Velocity,
            desiredVelocity,
            maxAcceleration * Time.deltaTime
        );

        Velocity = Vector3.ClampMagnitude(
            Velocity, maxSpeed
        );

        transform.position += Velocity * Time.deltaTime;

        UpdateRotation();

        if (showDebug)
        {
            Debug.DrawRay(
                transform.position,
                Velocity,
                Color.cyan
            );
        }
    }

    private Vector3 CombineBehaviours()
    {
        Vector3 result = Vector3.zero;
        float totalWeight = 0f;

        foreach (SteeringBehaviour behaviour in behaviours)
        {
            if (!behaviour.isActiveAndEnabled)
                continue;

            if (!behaviour.TryGetDesiredVelocity(
                this,
                out Vector3 desired,
                out float strength))
            {
                continue;
            }

            float effectiveWeight =
                behaviour.Weight * Mathf.Clamp01(strength);

            desired.y = 0f;

            Vector3 contribution =
                desired * effectiveWeight;

            result += contribution;
            totalWeight += effectiveWeight;

            if (showDebug)
            {
                Debug.DrawRay(
                    transform.position,
                    contribution,
                    behaviour.DebugColor
                );
            }
        }

        if (totalWeight > 0.0001f)
        {
            result /= totalWeight;
        }

        return Vector3.ClampMagnitude(result, maxSpeed);
    }

    private void UpdateRotation()
    {
        if (Velocity.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(Velocity);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}