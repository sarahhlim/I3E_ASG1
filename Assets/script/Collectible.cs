using UnityEngine;
public class Collectible : MonoBehaviour
{
    [Header("Audio")]
    [Tooltip("The chime sound to play when collected.")]
    public AudioClip chimeSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance?.AddPoint();

            // Play the chime sound at the collectible's position before hiding it
            if (chimeSound != null)
                AudioSource.PlayClipAtPoint(chimeSound, transform.position);

            gameObject.SetActive(false);
        }
    }
}