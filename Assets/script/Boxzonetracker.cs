using UnityEngine;



public class BoxZoneTracker : MonoBehaviour
{
    [Header("Matching")]
    [Tooltip("The tag of the box that belongs on this platform.")]
    public string requiredBoxTag = "pinkbox";

    // True when the correct box is currently sitting on this platform.
    public bool IsCorrectBoxPresent { get; private set; } = false;

    // Optional: visual feedback materials
    [Header("Visual Feedback (optional)")]
    public Renderer platformRenderer;
    public Material defaultMaterial;
    public Material correctMaterial;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(requiredBoxTag))
        {
            IsCorrectBoxPresent = true;
            Debug.Log($"[BoxZoneTracker] Correct box '{requiredBoxTag}' entered '{gameObject.tag}'.");
            UpdateVisual();
            CollectiblesManager.Instance?.CheckAllZones();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(requiredBoxTag))
        {
            IsCorrectBoxPresent = false;
            Debug.Log($"[BoxZoneTracker] Correct box '{requiredBoxTag}' left '{gameObject.tag}'.");
            UpdateVisual();
            CollectiblesManager.Instance?.CheckAllZones();
        }
    }

    void UpdateVisual()
    {
        if (platformRenderer == null) return;

        if (IsCorrectBoxPresent && correctMaterial != null)
            platformRenderer.material = correctMaterial;
        else if (defaultMaterial != null)
            platformRenderer.material = defaultMaterial;
    }
}