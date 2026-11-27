using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    InputAction moveAction;
    InputAction pivotAction;
    float lastPivot;
    Rigidbody rb;
    Animator animator;

    [SerializeField] Transform cameraTransform; // Leave empty to use Camera.main
    [SerializeField] float moveSpeed;          // Normal (out of stance) speed
    [SerializeField] float stepDistance = 1f;  // Distance per step (in stance)
    [SerializeField] float stepDuration = 0.25f;
    [SerializeField] float inputThreshold = 0.5f;
    [SerializeField] float turnSpeed = 720f;   // Degrees per second
    bool isStepping;
    bool canStep = true;
    float stepTimer;
    Vector3 stepDirection;

    [SerializeField] float pivotAngle = 90f;        // How far the pivot turns the player
    [SerializeField] float pivotDuration = 2.333f;  // Length of the pivot clip
    float pivotTimer;
    float pendingTurn;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        pivotAction = InputSystem.actions.FindAction("Pivot");
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    // Converts stick input into a world-space direction relative to the camera's view
    Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (cameraTransform == null)
            return new Vector3(input.x, 0f, input.y); // Fallback: world-space

        // Flatten camera axes onto the ground so pitch doesn't affect movement
        Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;

        return camRight * input.x + camForward * input.y;
    }

    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        bool inStance = animator.GetBool("Stance");

        float pivot = pivotAction.ReadValue<float>();
        bool pivotPressed = pivot != 0f && lastPivot == 0f;
        lastPivot = pivot;

        if (inStance && pivotPressed)
        {
            animator.SetTrigger(pivot < 0f ? "PivotLeft" : "PivotRight");
            pendingTurn = Mathf.Sign(pivot) * pivotAngle;
            pivotTimer = pivotDuration;
        }
        if (pivotTimer > 0f)
        {
            pivotTimer -= Time.deltaTime;
            if (pivotTimer <= 0f)
            {
                Debug.Log("Worked");
                Vector3 newForward = Quaternion.Euler(0f, pendingTurn, 0f) * transform.forward;
                rb.MoveRotation(Quaternion.LookRotation(newForward));
            }
        }

        // Steps only exist in stance; leaving stance cancels any step in progress
        if (!inStance)
        {
            isStepping = false;
            canStep = true;
            return;
        }

        bool pushed = input.magnitude > inputThreshold;

        // Stick must return to neutral before another step can start
        if (!pushed)
            canStep = true;

        if (!isStepping && pushed && canStep)
        {
            canStep = false;
            isStepping = true;
            stepTimer = 0f;
            stepDirection = GetCameraRelativeDirection(input).normalized;
        }
    }

    void FixedUpdate()
    {
        bool inStance = animator.GetBool("Stance");

        if (inStance)
        {
            if (isStepping)
            {
                stepTimer += Time.fixedDeltaTime;

                // Cover stepDistance over stepDuration, keeping Y so gravity still works
                Vector3 velocity = stepDirection * (stepDistance / stepDuration);
                rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

                if (stepTimer >= stepDuration)
                    isStepping = false;
            }
            else
            {
                // Stop sliding when the step is over
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            }

            bool backstepping = false;
            bool forwardstepping = false;
            bool sidestepping = false;
            bool sidestepLeft = false;

            if (isStepping)
            {
                float forwardDot = Vector3.Dot(stepDirection, transform.forward);
                float rightDot = Vector3.Dot(stepDirection, transform.right);

                if (Mathf.Abs(rightDot) > Mathf.Abs(forwardDot))
                {
                    sidestepping = rightDot > 0f;   // Right side step
                    sidestepLeft = rightDot < 0f;   // Left side step
                }
                else
                {
                    forwardstepping = forwardDot > 0f; // Forward step
                    backstepping = forwardDot < 0f;    // Backwards step
                }
            }

            animator.SetBool("Move", isStepping);
            animator.SetBool("Forwardstep", forwardstepping);
            animator.SetBool("Backstep", backstepping);
            animator.SetBool("Sidestep", sidestepping);
            animator.SetBool("Sidestep(L)", sidestepLeft);
        }
        else
        {
            // Normal continuous movement outside stance, relative to the camera
            Vector2 input = moveAction.ReadValue<Vector2>();
            Vector3 camDir = GetCameraRelativeDirection(input);
            Vector3 move = camDir * moveSpeed;

            // Keep the Y velocity so gravity still works
            rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

            // Turn to face the direction of movement
            if (input.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(camDir.normalized);
                rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));
            }

            animator.SetBool("Move", input != Vector2.zero);
            animator.SetBool("Forwardstep", false);
            animator.SetBool("Backstep", false);
            animator.SetBool("Sidestep", false);
            animator.SetBool("Sidestep(L)", false);
        }
    }
}