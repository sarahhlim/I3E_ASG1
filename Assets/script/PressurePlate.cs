using UnityEngine;
public class PressurePlate : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The plank GameObject that will appear when this plate is stepped on.")]
    public GameObject plank;

    [Tooltip("How long the plank stays visible in seconds.")]
    public float plankDuration = 10f;

    private float timer = 0f;
    private bool plankActive = false;

    void Start()
    {
        if (plank != null)
            plank.SetActive(false);
    }

    void Update()
    {
        if (plankActive)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                plankActive = false;
                if (plank != null)
                    plank.SetActive(false);

                Debug.Log("[PressurePlate] Plank disappeared!");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (plank != null)
            {
                plank.SetActive(true);
                timer = plankDuration;
                plankActive = true;
                Debug.Log("[PressurePlate] Plank appeared for " + plankDuration + " seconds!");
            }
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && plankActive)
        {
            timer = plankDuration;
        }
    }
}