using UnityEngine;

public class ArriveBehaviour : SteeringBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField, Min(0.01f)]
    private float slowingRadius = 6.66f;

    [SerializeField, Min(0f)]
    private float stoppingRadius = 2.6f;

    public Transform Target
    {
        get => target;
        set => target = value;
    }

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 1f;

        if (target == null)
            return false;

        Vector3 offset =
            target.position - agent.transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance <= stoppingRadius)
            return true;

        float speed = agent.MaxSpeed * Mathf.Clamp01(
            distance / slowingRadius
        );

        desiredVelocity = offset.normalized * speed;

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (target == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            target.position,
            slowingRadius
        );

        Gizmos.DrawLine(
            transform.position,
            target.position
        );
    }
}