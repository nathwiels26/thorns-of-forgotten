using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    //──────────── Public Fields ────────────
    [Header("Kecepatan")]
    public float moveSpeed = 3f;
    public float sprintMultiplier = 1.5f;

    [Header("Sprint")]
    public float maxSprintDuration = 4f;
    public float sprintCooldown   = 4.5f;

    [Header("Smooth Movement")]
    public float smoothTime = 0.1f;

    [Header("Animator")]
    public Animator animator;

    [Header("Audio Footstep")]
    public AudioSource footstepSource;
    public AudioClip   footstepClip;

    /* 🔒 Tambahan baru */
    [Header("External Lock")]
    public bool movementLocked = false;          // diubah MusicMemoryManager

    //──────────── Private Fields ────────────
    Vector2 inputDir, lastMoveDir, currentVelocity, smoothMoveDir;
    Rigidbody2D rb;

    float currentSpeed;
    float sprintTimer, cooldownTimer;
    bool  isSprinting, canSprint = true;

    //──────────── Unity Methods ────────────
    void Start()
    {
        rb           = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;
    }

    void Update()
    {
        /* 1. BLOKIR input jika movementLocked == true */
        if (movementLocked)
        {
            if (animator.speed != 0f) animator.speed = 0f;
            if (footstepSource.isPlaying) footstepSource.Stop();
            StopMovementCompletely();
            return;
        }

        /* 2. (opsional) Tetap dukung GameManager2 lama jika ada */
        if (GameManager2.instance != null && !GameManager2.instance.canMove)
        {
            if (animator.speed != 0f) animator.speed = 0f;
            if (footstepSource.isPlaying) footstepSource.Stop();
            StopMovementCompletely();
            return;
        }

        //── Kembalikan animator bila dibekukan
        if (animator.speed == 0f) animator.speed = 1f;

        //── Input Movement
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        inputDir    = new Vector2(moveX, moveY).normalized;

        //── Sprint Logic
        if (Input.GetKey(KeyCode.LeftShift) && canSprint)
        {
            if (!isSprinting) { isSprinting = true; sprintTimer = 0f; }
            sprintTimer  += Time.deltaTime;
            currentSpeed  = moveSpeed * sprintMultiplier;

            if (sprintTimer >= maxSprintDuration)
            {
                isSprinting = false;
                canSprint   = false;
                cooldownTimer = 0f;
            }
        }
        else
        {
            currentSpeed = moveSpeed;
            isSprinting  = false;
        }

        //── Sprint Cooldown
        if (!canSprint)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= sprintCooldown) canSprint = true;
        }

        //── Animator & Footstep
        bool isMoving = inputDir.sqrMagnitude > 0f;
        animator.SetBool("isMoving", isMoving);

        if (isMoving)
        {
            lastMoveDir = inputDir;
            animator.SetFloat("MoveX", inputDir.x);
            animator.SetFloat("MoveY", inputDir.y);

            if (!footstepSource.isPlaying && footstepClip)
                footstepSource.PlayOneShot(footstepClip);
        }
        else
        {
            animator.SetFloat("MoveX", lastMoveDir.x);
            animator.SetFloat("MoveY", lastMoveDir.y);

            if (footstepSource.isPlaying) footstepSource.Stop();
        }
    }

    void FixedUpdate()
    {
        smoothMoveDir = Vector2.SmoothDamp(
            smoothMoveDir,
            inputDir * currentSpeed,
            ref currentVelocity,
            smoothTime
        );
        rb.MovePosition(rb.position + smoothMoveDir * Time.fixedDeltaTime);
    }

    //──────────── Helper ────────────
    void StopMovementCompletely()
    {
        inputDir     = Vector2.zero;
        currentSpeed = 0f;
        isSprinting  = false;

        animator.SetBool("isMoving", false);
        animator.SetFloat("MoveX", lastMoveDir.x);
        animator.SetFloat("MoveY", lastMoveDir.y);
    }

    public void PlayFootstep()
    {
        if (movementLocked) return;
        if (GameManager2.instance != null && !GameManager2.instance.canMove) return;

        if (footstepClip != null)
            footstepSource.PlayOneShot(footstepClip);
    }

    /* 🔓 Fungsi publik supaya script lain bisa kunci / buka gerakan */
    public void LockMovement(bool state)
    {
        movementLocked = state;
        if (state) StopMovementCompletely();
    }
}
