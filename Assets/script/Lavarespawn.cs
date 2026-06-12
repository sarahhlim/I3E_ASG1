using UnityEngine;
public class LavaRespawn : MonoBehaviour
{
    private Transform respawnPoint;

    void Start()
    {
        // Find the respawn point by tag
        GameObject respawn = GameObject.FindGameObjectWithTag("respawn");
        if (respawn != null)
            respawnPoint = respawn.transform;
        else
            Debug.LogWarning("[LavaRespawn] No GameObject with tag 'respawn' found in the scene!");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && respawnPoint != null)
        {
            // Move the player back to the respawn point
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                // CharacterController must be disabled to teleport
                cc.enabled = false;
                other.transform.position = respawnPoint.position;
                cc.enabled = true;
            }
            else
            {
                other.transform.position = respawnPoint.position;
            }

            // Reset the player's velocity if they have a Rigidbody
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = Vector3.zero;

            Debug.Log("[LavaRespawn] Player touched lava and respawned!");
        }
    }
}