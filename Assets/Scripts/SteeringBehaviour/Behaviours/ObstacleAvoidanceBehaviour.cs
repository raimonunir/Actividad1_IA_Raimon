using UnityEngine;

public class ObstacleAvoidanceBehaviour : SteeringBehaviour
{
    [Header("Detection")]
    [SerializeField]
    private LayerMask obstacleLayers;

    [SerializeField, Min(0.01f)]
    private float lookAheadDistance = 3f;

    [SerializeField, Min(0.01f)]
    private float castRadius = 0.65f;

    [Header("Avoidance")]
    [SerializeField, Min(0f)]
    private float normalInfluence = 0.65f;

    private readonly Collider[] overlaps =
        new Collider[16];

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 0f;

        Vector3 origin = agent.transform.position;

        Vector3 direction =
            agent.Velocity.sqrMagnitude > 0.01f
                ? agent.Velocity.normalized
                : agent.transform.forward;

        direction.y = 0f;
        direction.Normalize();

        // Handle obstacles already overlapping the cast.

        int count = Physics.OverlapSphereNonAlloc(
            origin,
            castRadius,
            overlaps,
            obstacleLayers,
            QueryTriggerInteraction.Ignore
        );

        Vector3 escape = Vector3.zero;

        for (int i = 0; i < count; i++)
        {
            Collider obstacle = overlaps[i];

            Vector3 offset =
                origin - obstacle.ClosestPoint(origin);

            offset.y = 0f;

            // ClosestPoint may return the input position
            // when the origin is inside the collider.

            if (offset.sqrMagnitude < 0.0001f)
            {
                offset = origin - obstacle.bounds.center;
                offset.y = 0f;
            }

            if (offset.sqrMagnitude < 0.0001f)
                offset = -direction;

            escape += offset.normalized;
        }

        if (escape.sqrMagnitude > 0.0001f)
        {
            strength = 1f;

            desiredVelocity =
                escape.normalized * agent.MaxSpeed;

            return true;
        }

        // Anticipate obstacles in the movement direction.

        if (!Physics.SphereCast(
            origin,
            castRadius,
            direction,
            out RaycastHit hit,
            lookAheadDistance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        Vector3 normal = hit.normal;
        normal.y = 0f;

        if (normal.sqrMagnitude < 0.0001f)
            normal = -direction;

        normal.Normalize();

        Vector3 tangent =
            Vector3.Cross(Vector3.up, normal).normalized;

        // Prefer the tangent that best preserves movement.

        if (Vector3.Dot(tangent, direction) < -0.01f)
            tangent = -tangent;

        Vector3 avoidanceDirection =
            (tangent + normal * normalInfluence).normalized;

        strength = 1f - Mathf.Clamp01(
            hit.distance / lookAheadDistance
        );

        desiredVelocity =
            avoidanceDirection * agent.MaxSpeed;

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;

        SteeringManager agent =
            GetComponent<SteeringManager>();

        if (Application.isPlaying &&
            agent != null &&
            agent.Velocity.sqrMagnitude > 0.01f)
        {
            direction = agent.Velocity.normalized;
        }

        direction.y = 0f;
        direction.Normalize();

        Vector3 end =
            origin + direction * lookAheadDistance;

        Gizmos.color = new Color(1f, 0.65f, 0f);

        Gizmos.DrawWireSphere(origin, castRadius);
        Gizmos.DrawWireSphere(end, castRadius);
        Gizmos.DrawLine(origin, end);
    }
}