using UnityEngine;

[RequireComponent(typeof(ArriveBehaviour))]
public class RedBloodCell : MonoBehaviour
{
    [Header("Destinations")]
    [SerializeField]
    private Transform lung;

    [SerializeField]
    private Transform body;

    [SerializeField, Min(0.01f)]
    private float arrivalRadius = 1.2f;

    [Header("Oxygen")]
    [SerializeField]
    private OxygenManager oxygenManager;

    [SerializeField]
    private bool startsOxygenated = true;

    [Header("Visuals")]
    [SerializeField]
    private Renderer cellRenderer;

    [SerializeField]
    private Color oxygenatedColor = Color.red;

    [SerializeField]
    private Color deoxygenatedColor =
        new Color(0.35f, 0.02f, 0.05f);

    private ArriveBehaviour arrive;

    private Material cellMaterial;

    public bool HasOxygen { get; private set; }

    private void Awake()
    {
        arrive = GetComponent<ArriveBehaviour>();

        if (cellRenderer == null)
            cellRenderer = GetComponentInChildren<Renderer>();

        if (cellRenderer != null)
            cellMaterial = cellRenderer.material;
    }

    private void Start()
    {
        SetOxygenState(startsOxygenated);
    }

    private void LateUpdate()
    {
        if (arrive.Target == null)
            return;

        Vector3 offset =
            arrive.Target.position - transform.position;

        offset.y = 0f;

        if (offset.sqrMagnitude >
            arrivalRadius * arrivalRadius)
        {
            return;
        }

        if (HasOxygen)
        {
            // Delivery to Body.

            if (oxygenManager != null)
                oxygenManager.RecordDelivery();

            SetOxygenState(false);
        }
        else
        {
            // Oxygen pickup at Lung.

            SetOxygenState(true);
        }
    }

    private void SetOxygenState(bool oxygenated)
    {
        HasOxygen = oxygenated;

        arrive.Target = HasOxygen ? body : lung;

        if (cellMaterial != null)
        {
            cellMaterial.color =
                HasOxygen
                ? oxygenatedColor
                : deoxygenatedColor;
        }
    }

    private void OnDestroy()
    {
        if (cellMaterial != null)
            Destroy(cellMaterial);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        if (lung != null)
            Gizmos.DrawWireSphere(
                lung.position, arrivalRadius);

        if (body != null)
            Gizmos.DrawWireSphere(
                body.position, arrivalRadius);
    }
}