using UnityEngine;

public class SeparationBehaviour : SteeringBehaviour
{
    [Header("Perception")]
    [SerializeField, Min(0.01f)]
    private float separationRadius = 2f;

    [SerializeField]
    private LayerMask neighbourLayers;

    private readonly Collider[] neighbours =
        new Collider[64];

    public override bool TryGetDesiredVelocity(
        SteeringManager agent,
        out Vector3 desiredVelocity,
        out float strength)
    {
        desiredVelocity = Vector3.zero;
        strength = 0f;

        int count = Physics.OverlapSphereNonAlloc(
            agent.transform.position,
            separationRadius,
            neighbours,
            neighbourLayers,
            QueryTriggerInteraction.Ignore
        );

        Vector3 separation = Vector3.zero;

        for (int i = 0; i < count; i++)
        {
            SteeringManager neighbour =
                neighbours[i]
                .GetComponentInParent<SteeringManager>();

            if (neighbour == null || neighbour == agent)
                continue;

            Vector3 offset =
                agent.transform.position -
                neighbour.transform.position;

            offset.y = 0f;

            float distance = offset.magnitude;

            if (distance >= separationRadius)
                continue;

            float influence = 1f - Mathf.Clamp01(
                distance / separationRadius
            );

            Vector3 direction;

            if (distance < 0.001f)
            {
                direction =
                    agent.GetInstanceID() <
                    neighbour.GetInstanceID()
                    ? Vector3.right
                    : Vector3.left;
            }
            else
            {
                direction = offset / distance;
            }

            separation += direction * influence;
        }

        if (separation.sqrMagnitude < 0.0001f)
            return false;

        strength = Mathf.Clamp01(separation.magnitude);

        desiredVelocity =
            separation.normalized * agent.MaxSpeed;

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.65f, 0.2f, 1f);

        Gizmos.DrawWireSphere(
            transform.position,
            separationRadius
        );
    }
}