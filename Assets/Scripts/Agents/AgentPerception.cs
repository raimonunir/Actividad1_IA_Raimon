using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SteeringManager))]
public class AgentPerception : MonoBehaviour
{
    private static readonly List<SteeringManager> agents =
        new List<SteeringManager>();

    private SteeringManager agent;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRegistry()
    {
        agents.Clear();
    }

    private void Awake()
    {
        agent = GetComponent<SteeringManager>();
    }

    private void OnEnable()
    {
        if (agent != null && !agents.Contains(agent))
            agents.Add(agent);
    }

    private void OnDisable()
    {
        agents.Remove(agent);
    }

    public static SteeringManager FindNearest(
        SteeringManager observer,
        LayerMask targetLayers,
        float radius)
    {
        SteeringManager nearest = null;

        float minSqrDistance = radius * radius;

        foreach (SteeringManager candidate in agents)
        {
            if (candidate == null ||
                candidate == observer ||
                !candidate.isActiveAndEnabled)
            {
                continue;
            }

            int candidateLayer =
                1 << candidate.gameObject.layer;

            if ((targetLayers.value & candidateLayer) == 0)
                continue;

            Vector3 offset =
                candidate.transform.position -
                observer.transform.position;

            offset.y = 0f;

            float sqrDistance = offset.sqrMagnitude;

            if (sqrDistance < minSqrDistance)
            {
                minSqrDistance = sqrDistance;
                nearest = candidate;
            }
        }

        return nearest;
    }
}