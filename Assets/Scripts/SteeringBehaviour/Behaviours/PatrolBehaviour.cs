using UnityEngine;

public class PatrolBehaviour : SteeringBehaviour
{
    [SerializeField]
    private Transform[] waypoints;

    [SerializeField]
    private LayerMask threatLayers;

    [SerializeField]
    private float detectionRadius = 7f;

    [SerializeField]
    private float arrivalRadius = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float patrolSpeedFactor = 0.6f;

    private int currentIndex;

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 1f;

        // Pursuit takes over if a virus is detected.
        if (AgentPerception.FindNearest(
            agent,
            threatLayers,
            detectionRadius) != null)
        {
            return false;
        }

        if (waypoints == null ||
            waypoints.Length == 0)
        {
            return false;
        }

        Transform target = waypoints[currentIndex];

        if (target == null)
            return false;

        Vector3 offset =
            target.position - agent.transform.position;

        offset.y = 0f;

        if (offset.sqrMagnitude <=
            arrivalRadius * arrivalRadius)
        {
            currentIndex =
                (currentIndex + 1) % waypoints.Length;

            target = waypoints[currentIndex];

            if (target == null)
                return false;

            offset =
                target.position -
                agent.transform.position;

            offset.y = 0f;
        }

        desiredVelocity =
            offset.normalized *
            agent.MaxSpeed *
            patrolSpeedFactor;

        return true;
    }
}