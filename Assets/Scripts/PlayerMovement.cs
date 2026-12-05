using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int VelocityHash = Animator.StringToHash("Velocity");

    [SerializeField] Animator animator;
    [SerializeField] Transform orientation;

    public float moveSpeed;

    private Rigidbody rb;
    private Vector2 movementVector;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            movementVector = Vector2.zero;
            return;
        }

        movementVector = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (animator != null)
        {
            animator.SetFloat(VelocityHash, movementVector.magnitude);
        }
    }

    private void FixedUpdate()
    {
        if (orientation == null || movementVector.sqrMagnitude <= 0f)
        {
            return;
        }

        Vector3 moveDirection = orientation.forward * movementVector.y + orientation.right * movementVector.x;
        rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode.Force);
    }
}
