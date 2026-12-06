using UnityEngine;

public class PlateletMovement : MonoBehaviour
{
    [SerializeField]
    private Vector3 displacement = new Vector3(4, 0, 0);

    [SerializeField, Min(0.01f)]
    private float speed = 0.6f;

    private Vector3 startPosition;
    private float distance;
    private float travelled;

    private void Start()
    {
        startPosition = transform.position;
        displacement.y = 0f;
        distance = displacement.magnitude;
    }

    private void Update()
    {
        if (distance < 0.001f)
            return;

        travelled += speed * Time.deltaTime;

        float progress =
            Mathf.PingPong(travelled, distance) / distance;

        transform.position =
            startPosition + displacement * progress;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying
            ? startPosition
            : transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + displacement);
    }
}
