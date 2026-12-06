using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VirusPopulation : MonoBehaviour
{
    [Header("Population")]
    [SerializeField]
    private GameObject virusPrefab;

    [SerializeField]
    private Slider virusSlider;

    [SerializeField]
    private TMP_Text virusCountText;

    [Header("Spawn area")]
    [SerializeField]
    private Transform spawnCenter;

    [SerializeField]
    private Vector2 halfExtents =
        new Vector2(6f, 4f);

    [SerializeField]
    private LayerMask occupiedLayers;

    [SerializeField, Min(0.01f)]
    private float spawnRadius = 0.65f;

    private readonly List<GameObject> viruses =
        new List<GameObject>();

    private void Start()
    {
        virusSlider.wholeNumbers = true;

        virusSlider.onValueChanged.AddListener(
            SetPopulation
        );

        SetPopulation(virusSlider.value);
    }

    private void SetPopulation(float value)
    {
        int requestedCount =
            Mathf.RoundToInt(value);

        // Remove viruses.

        while (viruses.Count > requestedCount)
        {
            int index = viruses.Count - 1;

            GameObject virus = viruses[index];

            viruses.RemoveAt(index);

            virus.SetActive(false);

            Destroy(virus);
        }

        // Add viruses.

        while (viruses.Count < requestedCount)
        {
            if (!TryFindSpawnPosition(
                out Vector3 position))
            {
                Debug.LogWarning(
                    "No free position for a new virus."
                );

                break;
            }

            GameObject virus = Instantiate(
                virusPrefab,
                position,
                Quaternion.identity
            );

            viruses.Add(virus);
        }

        virusSlider.SetValueWithoutNotify(
            viruses.Count
        );

        if (virusCountText != null)
        {
            virusCountText.text =
                $"Viruses: {viruses.Count}";
        }
    }

    private bool TryFindSpawnPosition(
        out Vector3 position)
    {
        // Synchronize collider positions for this
        // occasional spawning operation.
        Physics.SyncTransforms();

        for (int attempt = 0; attempt < 32; attempt++)
        {
            position = spawnCenter.position +
                new Vector3(
                    Random.Range(
                        -halfExtents.x, halfExtents.x),
                    0f,
                    Random.Range(
                        -halfExtents.y, halfExtents.y)
                );

            bool occupied = Physics.CheckSphere(
                position,
                spawnRadius,
                occupiedLayers,
                QueryTriggerInteraction.Ignore
            );

            if (!occupied)
                return true;
        }

        position = Vector3.zero;

        return false;
    }

    private void OnDestroy()
    {
        if (virusSlider != null)
        {
            virusSlider.onValueChanged.RemoveListener(
                SetPopulation
            );
        }
    }
}