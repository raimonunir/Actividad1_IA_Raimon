using UnityEngine;

public abstract class SteeringBehaviour : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float weight = 1f;

    [SerializeField]
    private Color debugColor = Color.white;

    public float Weight => weight;
    public Color DebugColor => debugColor;

    public abstract bool TryGetDesiredVelocity(SteeringManager agent, out Vector3 desiredVelocity, out float strength);
}
