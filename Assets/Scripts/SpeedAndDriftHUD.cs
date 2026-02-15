using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class SpeedAndDriftHUD : MonoBehaviour
{
    public Rigidbody targetRigidbody;
    public DriftController driftController;

    public Text speedText;
    public Text driftText;

    void Update()
    {
        if (targetRigidbody != null && speedText != null)
        {
            float speedKph = targetRigidbody.velocity.magnitude * 3.6f;
            speedText.text = $"Speed: {speedKph:0} km/h";
        }

        if (driftController != null && driftText != null)
        {
            // Basic drift intensity: lateral velocity in local space
            Vector3 localVel = transform.InverseTransformDirection(targetRigidbody != null ? targetRigidbody.velocity : Vector3.zero);
            float lateral = Mathf.Abs(localVel.x);
            driftText.text = $"Drift: {lateral:0.00}";
        }
    }
}