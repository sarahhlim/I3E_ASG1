using UnityEngine;
using UnityEngine.InputSystem;
public class KeyPickup : MonoBehaviour
{
    [Tooltip("How close the player needs to be to pick up the key.")]
    public float pickupDistance = 2f;

    [Header("Audio")]
    [Tooltip("The sound to play when the key is picked up.")]
    public AudioClip pickupSound;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= pickupDistance && Keyboard.current.eKey.wasPressedThisFrame)
        {
            PickUpKey();
        }
    }

    void PickUpKey()
    {
        InventoryManager.Instance?.CollectKey();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Debug.Log("[KeyPickup] Key picked up!");
        gameObject.SetActive(false);
    }
}