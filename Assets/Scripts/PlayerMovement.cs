using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 12f;
    Vector3 velocity;
    public float gravity = -19.62f;
    public float jumpHeight = 8f;
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask; // should include moving platforms layer
    bool isGrounded;

    // Platform handling
    Vector3 platformVelocity = Vector3.zero;        // current platform world velocity
    Vector3 inheritedPlatformVelocity = Vector3.zero; // short-lived carry-over after jumping
    public float inheritDuration = 0.15f;           // how long to keep platform velocity after leaving ground
    float inheritTimer = 0f;
    public float platformCastRadius = 0.15f;        // small spherecast radius for ground detection

    void Update()
    {
        // 1) Ground check (your existing check)
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        // 2) Detect platform underfoot and read its velocity
        platformVelocity = Vector3.zero;
        if (isGrounded)
        {
            RaycastHit hit;
            float checkDist = groundDistance + 0.1f;
            // a small spherecast downward to hit the platform collider
            if (Physics.SphereCast(groundCheck.position, platformCastRadius, 
                Vector3.down, out hit, checkDist, groundMask, QueryTriggerInteraction.Ignore))
            {
                MovingPlatform mp = hit.collider.GetComponentInParent<MovingPlatform>();
                if (mp != null)
                {
                    platformVelocity = mp.Velocity;
                    // when grounded on a platform, refresh inherited velocity
                    inheritedPlatformVelocity = platformVelocity;
                    inheritTimer = inheritDuration;
                }
            }
        }

        // 3) Get input and base movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z; // local directional input

        // 4) Build final horizontal velocity:
        // Use platform horizontal velocity (x,z) while grounded, and allow a short inherited carry-over after leaving ground.
        Vector3 platformHorizontal = Vector3.zero;
        if (isGrounded)
        {
            platformHorizontal = new Vector3(platformVelocity.x, 0f, platformVelocity.z);
        }
        else
        {
            // If we've just left the platform, decay inheritedPlatformVelocity over inheritTimer
            if (inheritTimer > 0f)
            {
                float ratio = inheritTimer / inheritDuration; // 1 -> 0
                platformHorizontal = new Vector3(inheritedPlatformVelocity.x, 0f, inheritedPlatformVelocity.z) * ratio;
                inheritTimer -= Time.deltaTime;
            }
        }

        Vector3 finalHorizontalMove = (move * speed) + platformHorizontal;

        // 5) Jumping (preserve original vertical logic)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // keep vertical jump velocity as before
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            // optionally, when jumping we might keep some horizontal platform speed already in finalHorizontalMove
            // inheritedPlatformVelocity already set so carry-over will work automatically
        }

        // 6) Apply gravity to vertical velocity
        velocity.y += gravity * Time.deltaTime;

        // 7) Move character: horizontal (finalHorizontalMove) + vertical velocity
        // Note: finalHorizontalMove is in units/sec, so multiply by Time.deltaTime
        Vector3 totalMove = finalHorizontalMove + new Vector3(0f, velocity.y, 0f);
        controller.Move(totalMove * Time.deltaTime);
    }

    // Optional: visualize groundCheck sphere
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}


/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 12f;
    Vector3 velocity;
    public float gravity = -19.62f;
    public float jumpHeight = 8f;
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    bool isGrounded;
    
    void Update()
    {
        //applying custom groundCheck and resetting y-velocity
        isGrounded = Physics.CheckSphere(groundCheck.position, 
            groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        //getting user inputs
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        //applying users left-right and forward-backward movements
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);
        //applying jumping
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        //applying custom gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
*/