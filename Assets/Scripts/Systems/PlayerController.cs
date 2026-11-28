using System;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    CharacterController cc;
    Animator animator;
    Vector3 velocity;   // vertical velocity only

    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 5f;
    public float gravity = -5f;
    public float turnSpeed = 1440f;     // degrees per second
    public float yawOffset = 0f;       // try 90, -90 or 180 if the model faces sideways or backward
    public float minSpeed = 0.1f;


    void Awake() 
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    } 

    void Update()
    {
        Move();
        View();        
    }

    private void View()
    {
        Vector3 v = cc.velocity;
        v.y = 0;

        if(v.sqrMagnitude < minSpeed * minSpeed)
            return;
        
        Quaternion target = Quaternion.LookRotation(v) * Quaternion.Euler(0f, yawOffset, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
    }

    private void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        
        Vector3 camForward = Camera.main.transform.forward; 
        camForward.y = 0; 
        camForward.Normalize();
        
        Vector3 camRight = Camera.main.transform.right; 
        camRight.y = 0; 
        camRight.Normalize();
        
        Vector3 moveDir = (camForward * v + camRight * h).normalized;

        if (cc.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Input.GetButtonDown("Jump") && cc.isGrounded)
        {
            animator.SetTrigger("Jump");
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
        }

        // velocity.y = gravity * Time.deltaTime;
        velocity.y += gravity * Time.deltaTime;

        if(moveDir.sqrMagnitude > 0)
        {
            animator.SetTrigger("StartWalking");
        }
        else
        {
            animator.SetTrigger("StartIdle");
        }

        Vector3 motion = moveDir * moveSpeed + Vector3.up * velocity.y;
        cc.Move(motion * Time.deltaTime);

    }
}