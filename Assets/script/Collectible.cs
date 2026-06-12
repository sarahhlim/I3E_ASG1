using UnityEngine;
public class Collectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Check if it's the player touching it
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance?.AddPoint();
            gameObject.SetActive(false); // hide it after collecting
        }
    }
}