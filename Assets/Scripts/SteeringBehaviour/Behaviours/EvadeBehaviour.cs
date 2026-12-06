using UnityEngine;

public class EvadeBehaviour : SteeringBehaviour
{
    [SerializeField]
    private SteeringManager threat;

    [SerializeField, Min(0.01f)]
    private float detectionRadius = 5f;

    [SerializeField, Min(0f)]
    private float predictionTime = 0.7f;

    private Vector3 predictedPosition;

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 0f;

        if (threat == null || threat == agent)
            return false;

        Vector3 offset =
            agent.transform.position -
            threat.transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance >= detectionRadius)
            return false;

        predictedPosition =
            threat.transform.position +
            threat.Velocity * predictionTime;

        Vector3 escapeDirection =
            agent.transform.position - predictedPosition;

        escapeDirection.y = 0f;

        if (escapeDirection.sqrMagnitude < 0.0001f)
            escapeDirection = offset;

        if (escapeDirection.sqrMagnitude < 0.0001f)
            escapeDirection = agent.transform.right;

        strength = 1f - Mathf.Clamp01(
            distance / detectionRadius
        );

        desiredVelocity =
            escapeDirection.normalized * agent.MaxSpeed;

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