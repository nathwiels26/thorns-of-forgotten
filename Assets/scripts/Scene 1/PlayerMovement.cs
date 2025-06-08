using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float sprintMultiplier = 1.5f;

    public float maxSprintDuration = 4f;
    public float sprintCooldown = 4.5f;

    public float smoothTime = 0.1f; // Waktu transisi pergerakan
    public Animator animator;

    private Vector2 inputDir;
    private Vector2 lastMoveDir;
    private Vector2 currentVelocity;
    private Vector2 smoothMoveDir;

    private Rigidbody2D rb;

    private float currentSpeed;
    private float sprintTimer = 0f;
    private float cooldownTimer = 0f;

    private bool isSprinting = false;
    private bool canSprint = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        inputDir = new Vector2(moveX, moveY).normalized;

        // Sprint Logic
        if (Input.GetKey(KeyCode.LeftShift) && canSprint)
        {
            if (!isSprinting)
            {
                isSprinting = true;
                sprintTimer = 0f;
                Debug.Log("⚡ Sprint Aktif");
            }

            sprintTimer += Time.deltaTime;
            currentSpeed = moveSpeed * sprintMultiplier;

            if (sprintTimer >= maxSprintDuration)
            {
                isSprinting = false;
                canSprint = false;
                cooldownTimer = 0f;
                Debug.Log("🕓 Sprint Berakhir, Cooldown...");
            }
        }
        else
        {
            currentSpeed = moveSpeed;
            isSprinting = false;
        }

        // Cooldown logic
        if (!canSprint)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= sprintCooldown)
            {
                canSprint = true;
                Debug.Log("✅ Sprint Siap Digunakan Lagi");
            }
        }

        // Animasi
        bool isMoving = inputDir.magnitude > 0;
        animator.SetBool("isMoving", isMoving);

        if (isMoving)
        {
            lastMoveDir = inputDir;
            animator.SetFloat("MoveX", inputDir.x);
            animator.SetFloat("MoveY", inputDir.y);
        }
        else
        {
            animator.SetFloat("MoveX", lastMoveDir.x);
            animator.SetFloat("MoveY", lastMoveDir.y);
        }
    }

    void FixedUpdate()
    {
        // SMOOTH MOVEMENT pakai Vector2.SmoothDamp
        smoothMoveDir = Vector2.SmoothDamp(smoothMoveDir, inputDir * currentSpeed, ref currentVelocity, smoothTime);
        rb.MovePosition(rb.position + smoothMoveDir * Time.fixedDeltaTime);
    }
}
