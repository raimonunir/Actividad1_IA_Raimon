using UnityEngine;

public class PursuitBehaviour : SteeringBehaviour
{
    [SerializeField]
    private LayerMask targetLayers;

    [SerializeField, Min(0.01f)]
    private float detectionRadius = 30f;

    private SteeringManager target;

    [SerializeField, Min(0f)]
    private float predictionTime = 0.5f;

    [SerializeField, Min(0f)]
    private float stoppingDistance = 0.6f;

    [SerializeField, Min(0.01f)]
    private float slowingRadius = 2f;

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 1f;

        target = AgentPerception.FindNearest(
            agent,
            targetLayers,
            detectionRadius
        );

        if (target == null || target == agent)
            return false;

        Vector3 offset =
            target.transform.position -
            agent.transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance <= stoppingDistance)
            return true;

        // Reduce prediction when approaching the target.
        float approachFactor = Mathf.Clamp01(
            (distance - stoppingDistance) /
            slowingRadius
        );

        Vector3 predictedPosition =
            target.transform.position +
            target.Velocity *
            predictionTime *
            approachFactor;

        Vector3 direction =
            predictedPosition -
            agent.transform.position;

        direction.y = 0f;

        float speed =
            agent.MaxSpeed * approachFactor;

        desiredVelocity =
            direction.normalized * speed;

        return true;
    }
}