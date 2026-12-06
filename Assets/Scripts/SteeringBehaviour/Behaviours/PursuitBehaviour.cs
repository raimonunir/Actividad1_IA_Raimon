using UnityEngine;

public class PursuitBehaviour : SteeringBehaviour
{
    [SerializeField]
    private SteeringManager target;

    [SerializeField, Min(0f)]
    private float predictionTime = 0.5f;

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 1f;

        if (target == null || target == agent)
            return false;

        Vector3 predictedPosition =
            target.transform.position +
            target.Velocity * predictionTime;

        Vector3 direction =
            predictedPosition - agent.transform.position;

        direction.y = 0f;

        desiredVelocity =
            direction.normalized * agent.MaxSpeed;

        return true;
    }
}