using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class SimpleMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    // Sprint settings
    public float sprintMultiplier = 2f;
    public float sprintDuration = 0.4f;
    public float sprintCooldown = 1.5f;

    public Animator anim;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private bool isRunning;
    private bool isSprinting = false;
    private bool sprintAvailable = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    // Called by PlayerInput (Send Messages)
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        // BLOCK diagonal movement
        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            moveInput = new Vector2(moveInput.x, 0);
        else
            moveInput = new Vector2(0, moveInput.y);
    }

    // Sprint Input (Shift key)
    public void OnSprint(InputValue value)
    {
        if (!value.isPressed) return;
        if (!sprintAvailable) return;

        StartCoroutine(SprintRoutine());
    }

    System.Collections.IEnumerator SprintRoutine()
    {
        sprintAvailable = false;

        isSprinting = true;
        anim.SetBool("isSprinting", true);

        yield return new WaitForSeconds(sprintDuration);

        isSprinting = false;
        anim.SetBool("isSprinting", false);

        yield return new WaitForSeconds(sprintCooldown);

        sprintAvailable = true;
    }

    void Update()
    {
        Animate();
    }

    void FixedUpdate()
    {
        float speed = moveSpeed * (isSprinting ? sprintMultiplier : 1f);
        rb.linearVelocity = moveInput * speed;
    }

    void Animate()
    {
        isRunning = moveInput.sqrMagnitude > 0.01f;

        anim.SetBool("isRunning", isRunning);

        if (isRunning)
        {
            anim.SetFloat("X", moveInput.x);
            anim.SetFloat("Y", moveInput.y);
        }
    }
}


