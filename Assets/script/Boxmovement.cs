using UnityEngine;



[RequireComponent(typeof(Rigidbody))]
public class BoxMovement : MonoBehaviour
{
    [Header("Physics Feel")]
    [Tooltip("Drag applied to slow the box after being pushed.")]
    public float drag = 3f;

    [Tooltip("Angular drag to prevent spinning.")]
    public float angularDrag = 5f;

    [Tooltip("Constrain the box to move only on the XZ plane (recommended for top-down/3D puzzle).")]
    public bool lockVerticalMovement = true;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = drag;
        rb.angularDamping = angularDrag;

        if (lockVerticalMovement)
        {
            rb.constraints = RigidbodyConstraints.FreezePositionY
                           | RigidbodyConstraints.FreezeRotationX
                           | RigidbodyConstraints.FreezeRotationZ;
        }
    }
}