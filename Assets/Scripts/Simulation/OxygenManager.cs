using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OxygenManager : MonoBehaviour
{
    [Header("Measurement")]
    [SerializeField, Min(1f)]
    private float windowSeconds = 20f;

    [SerializeField, Min(0f)]
    private float referenceDeliveries;

    [Header("UI")]
    [SerializeField]
    private TMP_Text oxygenText;

    [SerializeField]
    private TMP_Text deliveriesText;

    [Header("Runtime values")]
    [SerializeField]
    private int deliveriesInWindow;

    [SerializeField]
    private int totalDeliveries;

    [SerializeField]
    private float relativeOxygen;

    private readonly Queue<float> deliveryTimes =
        new Queue<float>();

    private float startTime;

    private void Start()
    {
        startTime = Time.time;
    }

    public void RecordDelivery()
    {
        deliveryTimes.Enqueue(Time.time);
        totalDeliveries++;
    }

    private void Update()
    {
        float cutoff = Time.time - windowSeconds;

        while (deliveryTimes.Count > 0 &&
               deliveryTimes.Peek() < cutoff)
        {
            deliveryTimes.Dequeue();
        }

        deliveriesInWindow = deliveryTimes.Count;

        bool windowReady =
            Time.time - startTime >= windowSeconds;

        bool referenceReady =
            referenceDeliveries > 0f;

        if (windowReady && referenceReady)
        {
            relativeOxygen =
                100f * deliveriesInWindow /
                referenceDeliveries;
        }
        else
        {
            relativeOxygen = 0f;
        }

        if (oxygenText != null)
        {
            oxygenText.text =
                windowReady && referenceReady
                ? $"O2 Transport: {relativeOxygen:F1}%"
                : "O2 Transport: --";
        }

        if (deliveriesText != null)
        {
            deliveriesText.text =
                $"Deliveries ({windowSeconds:F0}s): " +
                deliveriesInWindow;
        }
    }
}