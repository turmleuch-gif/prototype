using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    CharacterController cc;
    Animator animator;
    Vector3 velocity;   // vertical velocity only

    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpHeight = 5f;
    public float gravity = -5f;
    public float rotatioSmoothTime = 0.1f;
    public float yawOffset = 0f;       // try 90, -90 or 180 if the model faces sideways or backward
    public float minSpeed = 0.1f;

    [Header("Ground Check")]
    public LayerMask groundLayers;
    public float groundCheckRadius = 0.5f;
    public float groundCheckOffset = 0.05f;   // how far below the feet to check

    Transform cam;
    float rotationalVelocity;

    [SerializeField] float maxProbe = 3f, blendLead = 0.3f;

    void Awake() 
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        cam = Camera.main.transform;
    } 

    void Update()
    {
        Move();
    }

    
    int airFrames;

    private void Move()
    {
        bool isGrounded = CheckGrounded();
        airFrames = isGrounded ? 0 : airFrames + 1;
        isGrounded = airFrames < 3;   // grounded unless airborne for 3+ frames

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector3 moveDir = Vector3.zero;
        float targetSpeed = 0f;


        if(input.sqrMagnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationalVelocity, rotatioSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            targetSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Input.GetButton("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
            animator.SetTrigger("Jump");
        }

        float distance = float.PositiveInfinity;
        if (Physics.SphereCast(transform.position + Vector3.up * 0.5f, 0.2f,Vector3.down, out var hit, maxProbe, groundLayers))
            distance = hit.distance - 0.5f;

        velocity.y += gravity * Time.deltaTime;

        bool falling = -velocity.y > 0.5f;
        float timeToImpact = falling ? distance / -velocity.y : float.PositiveInfinity;
        bool landingImminent = falling && timeToImpact < blendLead + 0.05f;

        Vector3 motion = moveDir * targetSpeed + Vector3.up * velocity.y;

        cc.Move(motion * Time.deltaTime);

        animator.SetFloat("Speed", targetSpeed, 0.1f, Time.deltaTime);
        animator.SetBool("Grounded", isGrounded);
        animator.SetBool("LandingImminent", landingImminent);
    }

    bool CheckGrounded()
    {
        // Bottom of the capsule
        Vector3 origin = transform.position + Vector3.up * (0.5f - groundCheckOffset);
        return Physics.CheckSphere(origin, groundCheckRadius, groundLayers, QueryTriggerInteraction.Ignore);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + Vector3.up * (0.5f - groundCheckOffset);
        Gizmos.DrawWireSphere(origin, groundCheckRadius);
    }
}