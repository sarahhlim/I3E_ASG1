using UnityEngine;
using UnityEngine.InputSystem;
public class PointDoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [Tooltip("How far the door rotates when opened (in degrees).")]
    public float openAngle = 90f;

    [Tooltip("How fast the door opens and closes.")]
    public float speed = 3f;

    [Tooltip("How close the player needs to be to interact.")]
    public float interactDistance = 3f;

    [Tooltip("How many points the player needs to open this door.")]
    public int requiredPoints = 9;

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
            if (ScoreManager.Instance != null && ScoreManager.Instance.score >= requiredPoints)
            {
                isOpen = !isOpen;
                Debug.Log("[PointDoorController] Door " + (isOpen ? "opened!" : "closed!"));
            }
            else
            {
                int current = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;
                Debug.Log("[PointDoorController] Need " + requiredPoints + " points. You have " + current + ".");
            }
        }

        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * speed);
    }
}