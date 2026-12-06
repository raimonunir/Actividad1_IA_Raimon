using UnityEngine;

public class EvadeBehaviour : SteeringBehaviour
{
    [SerializeField]
    private LayerMask threatLayers;

    private SteeringManager threat;

    [SerializeField, Min(0.01f)]
    private float detectionRadius = 5f;

    [SerializeField, Min(0f)]
    private float predictionTime = 0.7f;

    [SerializeField, Min(0f)]
    private float lateralInfluence = 2f;

    private Vector3 predictedPosition;

    private ArriveBehaviour arrive;

    private int avoidanceSide;

    private void Awake()
    {
        arrive = GetComponent<ArriveBehaviour>();
    }

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 0f;

        SteeringManager detectedThreat =
        AgentPerception.FindNearest(
            agent,
            threatLayers,
            detectionRadius
        );

        if (detectedThreat != threat)
        {
            avoidanceSide = 0;
            threat = detectedThreat;
        }

        if (threat == null || threat == agent)
        {
            avoidanceSide = 0;
            return false;
        }

        Vector3 offset =
            agent.transform.position -
            threat.transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance >= detectionRadius)
        {
            avoidanceSide = 0;
            return false;
        }

        predictedPosition =
            threat.transform.position +
            threat.Velocity * predictionTime;

        Vector3 escapeDirection =
            agent.transform.position -
            predictedPosition;

        escapeDirection.y = 0f;

        if (escapeDirection.sqrMagnitude < 0.0001f)
            escapeDirection = offset;

        if (escapeDirection.sqrMagnitude < 0.0001f)
            escapeDirection = Vector3.right;

        escapeDirection.Normalize();

        // Avoid cancellation with Arrive.

        if (arrive != null &&
            arrive.isActiveAndEnabled &&
            arrive.Target != null)
        {
            Vector3 goalDirection =
                arrive.Target.position -
                agent.transform.position;

            goalDirection.y = 0f;

            if (goalDirection.sqrMagnitude > 0.0001f)
            {
                goalDirection.Normalize();

                float alignment = Vector3.Dot(
                    escapeDirection,
                    goalDirection
                );

                float conflict = Mathf.Clamp01(
                    (-alignment - 0.3f) / 0.7f
                );

                if (conflict > 0f)
                {
                    Vector3 tangent = Vector3.Cross(
                        Vector3.up,
                        escapeDirection
                    ).normalized;

                    if (avoidanceSide == 0)
                    {
                        avoidanceSide = Vector3.Dot(
                            tangent,
                            goalDirection
                        ) >= 0f ? 1 : -1;
                    }

                    escapeDirection = (
                        escapeDirection +
                        tangent *
                        avoidanceSide *
                        lateralInfluence *
                        conflict
                    ).normalized;
                }
            }
        }

        strength = 1f - Mathf.Clamp01(
            distance / detectionRadius
        );

        desiredVelocity =
            escapeDirection * agent.MaxSpeed;

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius
        );

        if (Application.isPlaying && threat != null)
        {
            Gizmos.color = Color.magenta;

            Gizmos.DrawWireSphere(
                predictedPosition, 0.25f
            );

            Gizmos.DrawLine(
                threat.transform.position,
                predictedPosition
            );
        }
    }
}