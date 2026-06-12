using UnityEngine;

// Attach this to any GameObject in the scene (e.g. an empty called "GameManager").
// Drag all objects tagged "collectibles" into the collectibles array in the Inspector.
// They will be hidden at the start and only appear once all three boxes
// are on their correct platforms simultaneously.

public class CollectiblesManager : MonoBehaviour
{
    // Singleton so BoxZoneTracker can reach this easily.
    public static CollectiblesManager Instance { get; private set; }

    [Header("Setup")]
    [Tooltip("Drag all collectible GameObjects here.")]
    public GameObject[] collectibles;

    [Tooltip("All three platform zone trackers. Drag pinkarea, redarea, bluearea here.")]
    public BoxZoneTracker[] zones;

    [Header("State")]
    [SerializeField, Tooltip("Read-only: are all boxes correctly placed?")]
    private bool puzzleSolved = false;

    void Awake()
    {
        // Simple singleton — only one CollectiblesManager should exist.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Hide all collectibles at the start.
        SetCollectiblesActive(false);
    }

    // Called by BoxZoneTracker whenever a box enters or exits a platform.
    public void CheckAllZones()
    {
        if (zones == null || zones.Length < 3)
        {
            Debug.LogWarning("[CollectiblesManager] Less than 3 zones assigned. Please assign all 3 platforms.");
            return;
        }

        bool allCorrect = true;
        foreach (BoxZoneTracker zone in zones)
        {
            if (zone == null || !zone.IsCorrectBoxPresent)
            {
                allCorrect = false;
                break;
            }
        }

        if (allCorrect && !puzzleSolved)
        {
            puzzleSolved = true;
            Debug.Log("[CollectiblesManager] Puzzle solved! Showing collectibles.");
            SetCollectiblesActive(true);
            OnPuzzleSolved();
        }
        else if (!allCorrect && puzzleSolved)
        {
            // A box was moved off its platform after solving — hide collectibles again.
            puzzleSolved = false;
            Debug.Log("[CollectiblesManager] A box was moved off. Hiding collectibles.");
            SetCollectiblesActive(false);
        }
    }

    void SetCollectiblesActive(bool active)
    {
        if (collectibles == null) return;
        foreach (GameObject obj in collectibles)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }

    // Hook: override or extend this for animations, sounds, UI popups, etc.
    void OnPuzzleSolved()
    {
        // Example: play a sound, trigger a particle effect, show UI.
        // AudioSource.PlayClipAtPoint(solveSound, transform.position);
        Debug.Log("[CollectiblesManager] All boxes on correct platforms!");
    }
}