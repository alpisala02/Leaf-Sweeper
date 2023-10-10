using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Transform orientation;
    Rigidbody rb; 
    Vector2 movementVector;
    Vector3 moveDirection;

    public float moveSpeed;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        movementVector = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        animator.SetFloat("Velocity",movementVector.magnitude);
    }
    void FixedUpdate()
    {
        moveDirection = orientation.forward * movementVector.y + orientation.right * movementVector.x;
        rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode.Force);
    }
}
