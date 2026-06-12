using UnityEngine;
using UnityEngine.InputSystem;


public class KeyPickup : MonoBehaviour
{
    [Tooltip("How close the player needs to be to pick up the key.")]
    public float pickupDistance = 2f;

    private Transform player;
    private bool playerNearby = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        playerNearby = distance <= pickupDistance;

        if (playerNearby && Keyboard.current.eKey.wasPressedThisFrame)
        {
            PickUpKey();
        }
    }

    void PickUpKey()
    {
        InventoryManager.Instance?.CollectKey();
        Debug.Log("[KeyPickup] Key picked up!");
        gameObject.SetActive(false);
    }
}