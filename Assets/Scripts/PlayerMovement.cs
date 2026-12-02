using Microlight.MicroBar;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")] 
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;
    [SerializeField] private InputAction move;
    [SerializeField] private InputAction shoot;
    [SerializeField] private InputAction dash;

    [Header("Movement Settings")] 
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float rotationForce = 2.5f;
    [SerializeField] private float walkSpeed = 4f;

    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 25f;
    [SerializeField] private float groundRegenRate = 35f;
    [SerializeField] private float airRegenRate = 12f;
    [SerializeField] private float minStaminaToThrust = 5f;
    [SerializeField] private MicroBar staminaBar;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float dashCooldown = 0.6f;
    [SerializeField] private float dashStaminaCost = 20f;
    [SerializeField] private ParticleSystem dashParticleSystem;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private float groundTurnSpeed = 12f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Particle Systems")] 
    [SerializeField] private ParticleSystem thrustParticleSystem;
    [SerializeField] private ParticleSystem leftThrustParticleSystem;
    [SerializeField] private ParticleSystem rightThrustParticleSystem;

    Rigidbody rb;
    AudioSource audioSource;
    PlayerShooting playerShooting;
    Animator animator;
    private bool isGrounded;
    private float currentStamina;
    private bool canThrust = true;
    private bool isDashing;
    private float dashTimeRemaining;
    private float nextDashTime;
    private Vector3 dashDirection;
    private bool previousUseGravity;

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
        shoot.Enable();
        move.Enable();
        dash.Enable();
        dash.performed += OnDashPerformed;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        playerShooting = GetComponent<PlayerShooting>();
        animator = GetComponentInChildren<Animator>();
        currentStamina = maxStamina;
        if (staminaBar != null)
        {
            staminaBar.Initialize(maxStamina);
        }
    }

    void OnDisable()
    {
        dash.performed -= OnDashPerformed;
        thrust.Disable();
        rotation.Disable();
        shoot.Disable();
        move.Disable();
    }

    void FixedUpdate()
    {
        CheckGround();

        if (isDashing)
        {
            ProcessDash();
            ProcessShooting();
            return;
        }

        bool wantsToThrust = thrust.IsPressed();
        bool activeThrust = wantsToThrust && canThrust && currentStamina > 0.01f;

        UpdateStamina(activeThrust);

        if (activeThrust)
        {
            ProcessThrust(activeThrust);
            ProcessRotation();
            UpdateAirFacing();
        }
        else if (isGrounded)
        {
            StopThrusting();
            StopRotation();
            UpdateAirFacing();
            ProcessGroundMovement();
        }
        else
        {
            ProcessThrust(activeThrust);
            ProcessRotation();
            UpdateAirFacing();
            UpdateGroundAnimator(false);
        }

        ProcessShooting();
    }

    private void CheckGround()
    {
        Vector3 origin = groundCheck != null
            ? groundCheck.position
            : transform.position + Vector3.down * 0.5f;

        isGrounded = Physics.CheckSphere(origin, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }

    private void ProcessGroundMovement()
    {
        rb.freezeRotation = true;

        float moveInput = move.ReadValue<float>();
        bool isMovingOnGround = Mathf.Abs(moveInput) > 0.01f;

        rb.MoveRotation(Quaternion.Slerp(rb.rotation, Quaternion.identity, groundTurnSpeed * Time.fixedDeltaTime));
        UpdateVisualFacing(moveInput);

        Vector3 vel = rb.linearVelocity;
        vel.x = moveInput * walkSpeed;
        rb.linearVelocity = vel;

        UpdateGroundAnimator(isMovingOnGround);
    }

    private void UpdateGroundAnimator(bool isRunning)
    {
        if (animator == null) return;
        animator.SetBool("isRunning", isRunning);
    }

    private void UpdateAirFacing()
    {
        float airTurnInput = rotation.ReadValue<float>();
        if (Mathf.Abs(airTurnInput) <= 0.01f)
        {
            airTurnInput = move.ReadValue<float>();
        }
        UpdateVisualFacing(airTurnInput);
    }

    /// <summary>
    /// Processes the shooting input and triggers the shooting action if the shoot input is triggered.
    /// </summary>
    private void ProcessShooting()
    {
        if (shoot.IsPressed()) playerShooting.Shoot();
    }

    private void ProcessRotation()
    {
        rb.freezeRotation = true; // Freezing rotation so we can manually rotate.

        float rotationValue = rotation.ReadValue<float>();
        if (rotationValue < 0)
        {
            RotateRight();
        }
        else if (rotationValue > 0)
        {
            RotateLeft();
        }
        else StopRotation();
    }

    /// <summary>
    /// Rotates the player object to the left and manages the particle systems for left and right thrust effects.
    /// </summary>
    private void RotateLeft()
    {
        transform.Rotate(Vector3.back * rotationForce);
        if (!leftThrustParticleSystem.isPlaying)
        {
            rightThrustParticleSystem.Stop();
            leftThrustParticleSystem.Play();
        }
    }
    /// <summary>
    /// Rotates the player object to the right and manages the particle systems for left and right thrust effects.
    /// </summary>
    private void RotateRight()
    {
        transform.Rotate(Vector3.forward * rotationForce);
        if (!rightThrustParticleSystem.isPlaying)
        {
            leftThrustParticleSystem.Stop();
            rightThrustParticleSystem.Play();
        }
    }
    /// <summary>
    /// Stops the rotation action by stopping the left and right thrust particle systems.
    /// </summary>
    private void StopRotation()
    {
        rightThrustParticleSystem.Stop();
        leftThrustParticleSystem.Stop();            
    }

    private void ProcessThrust(bool canApplyThrust)
    {
        if (canApplyThrust)
        {
            StartThrusting();
            SetFlying(true);
        }
        else
        {
            StopThrusting();
            SetFlying(false);
        }
    }
    /// <summary>
    /// Starts the thrusting action by playing the particle system and audio source.
    /// </summary>
    private void StartThrusting()
    {
        if (!canThrust || currentStamina <= 0.01f)
        {
            StopThrusting();
            return;
        }
        rb.AddRelativeForce(Vector3.up * moveForce);

        if (!thrustParticleSystem.isPlaying)
        {
            thrustParticleSystem.Play();
        }
    }

    /// <summary>
    /// Stops the thrusting action by stopping the particle system and audio source.
    /// </summary>
    private void StopThrusting()
    {
        if (thrustParticleSystem != null) thrustParticleSystem.Stop();
        SetFlying(false);
    }

    private void SetFlying(bool flying)
    {
        if (animator != null)
        {
            animator.SetBool("isFlying", flying);
        }
    }

    public void ResetMovementState()
    {
        StopThrusting();
        StopRotation();
        SetFlying(false);
        UpdateGroundAnimator(false);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origin = groundCheck != null
            ? groundCheck.position
            : transform.position + Vector3.down * 0.5f;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, groundCheckRadius);
    }

    private void UpdateVisualFacing(float horizontalInput)
    {
        if (animator == null) return;

        float targetY = animator.transform.localEulerAngles.y;
        if (horizontalInput > 0.01f)
            targetY = 90f;
        else if (horizontalInput < -0.01f)
            targetY = -90f;

        Quaternion targetVisualRot = Quaternion.Euler(0f, targetY, 0f);
        animator.transform.localRotation = Quaternion.Slerp(
            animator.transform.localRotation,
            targetVisualRot,
            groundTurnSpeed * Time.fixedDeltaTime
        );
    }

    private void UpdateStamina(bool isThrusting)
    {
        float previousStamina = currentStamina;

        if (isThrusting)
        {
            // Drain stamina continuously while actively thrusting
            currentStamina = Mathf.Max(0f, currentStamina - staminaDrainRate * Time.fixedDeltaTime);
            if (currentStamina <= 0.01f)
            {
                // Block further thrust once stamina is depleted
                canThrust = false;
            }
        }
        else
        {
            // Regenerate faster on the ground than in mid-air
            float regenRate = isGrounded ? groundRegenRate : airRegenRate;
            currentStamina = Mathf.Min(maxStamina, currentStamina + regenRate * Time.fixedDeltaTime);

            // Re-enable thrust once stamina recovers above the minimum threshold
            if (!canThrust && currentStamina >= minStaminaToThrust)
            {
                canThrust = true;
            }
        }

        // Update the UI bar and choose animation direction based on stamina change
        if (staminaBar != null && !Mathf.Approximately(currentStamina, previousStamina))
        {
            UpdateAnim animType = currentStamina < previousStamina ? UpdateAnim.Damage : UpdateAnim.Heal;
            staminaBar.UpdateBar(currentStamina, animType);
        }
    }

    private void OnDashPerformed(InputAction.CallbackContext ctx)
    {
        // Forward input action trigger to dash initialization logic
        TryStartDash();
    }
    private void TryStartDash()
    {
        // Prevent dashing if already dashing, on cooldown, or lacking stamina
        if (isDashing || Time.time < nextDashTime) return;
        if (currentStamina < dashStaminaCost) return;

        float moveX = move.ReadValue<float>();
        Vector3 dir = Vector3.zero;

        // Prefer horizontal input; otherwise use the character's facing direction
        if (Mathf.Abs(moveX) > 0.05f) 
            dir = new Vector3(Mathf.Sign(moveX), 0f, 0f);
        else if (animator != null)
        {
            float yAngle = animator.transform.localEulerAngles.y;
            float facingSign = (yAngle > 180f || Mathf.Approximately(yAngle, -90f)) ? -1f : 1f;
            dir = new Vector3(facingSign, 0f, 0f);
        }
        else
        {
            dir = Vector3.right;
        }

        // Set dash state, cooldown, and consume stamina
        dashDirection = dir.normalized;
        isDashing = true;
        dashTimeRemaining = dashDuration;
        nextDashTime = Time.time + dashCooldown;

        // Spend dash stamina and block thrusting if stamina hits zero
        currentStamina = Mathf.Max(0f, currentStamina - dashStaminaCost);
        if (currentStamina <= 0.01f) canThrust = false;
        if (staminaBar != null)      staminaBar.UpdateBar(currentStamina, UpdateAnim.Damage);

        // Disable gravity temporarily for a flat horizontal burst
        if (rb != null)
        {
            previousUseGravity = rb.useGravity;
            rb.useGravity = false;
        }

        // Restart dash particle burst and trigger dash animation state
        if (dashParticleSystem != null) dashParticleSystem.Play();
        if (animator != null) animator.SetBool("isDashing", true);
    }

    private void ProcessDash()
    {
        dashTimeRemaining -= Time.fixedDeltaTime;

        // Drive horizontal velocity during the dash while keeping Z locked to 0
        if (rb != null)
        {
            Vector3 vel = dashDirection * dashSpeed;
            vel.z = 0f;
            rb.linearVelocity = vel;
        }
        else
        {
            transform.position += dashDirection * (dashSpeed * Time.fixedDeltaTime);
        }

        if (dashTimeRemaining <= 0f)
        {
            EndDash();
        }
    }

    private void EndDash()
    {
        isDashing = false;

        // Restore original gravity state and dampen residual speed to avoid overshooting
        if (rb != null)
        {
            rb.useGravity = previousUseGravity;
            rb.linearVelocity *= 0.5f;
        }

        if (animator != null)
        {
            animator.SetBool("isDashing", false);
        }
    }
}