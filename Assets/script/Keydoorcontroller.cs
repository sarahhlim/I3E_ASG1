using UnityEngine;
using UnityEngine.InputSystem;
public class KeyDoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [Tooltip("How far the door rotates when opened (in degrees).")]
    public float openAngle = 90f;

    [Tooltip("How fast the door opens and closes.")]
    public float speed = 3f;

    [Tooltip("How close the player needs to be to interact.")]
    public float interactDistance = 3f;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Transform player;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= interactDistance && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (InventoryManager.Instance != null && InventoryManager.Instance.HasKey)
            {
                isOpen = !isOpen;
                Debug.Log("[KeyDoorController] Door " + (isOpen ? "opened" : "closed") + " with key!");
            }
            else
            {
                Debug.Log("[KeyDoorController] You need a key to open this door!");
            }
        }

        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * speed);
    }
}