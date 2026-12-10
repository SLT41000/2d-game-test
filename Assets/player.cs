using UnityEngine;

public class player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 6.62f;
    [SerializeField] private float attackRadius = .81f;
    [SerializeField] private Transform attackpoint;
    [SerializeField] private LayerMask whatIsEnemy;

    private Animator animator;
    private Rigidbody2D body;
    private Collider2D capsule;
    private ContactFilter2D groundFilter;
    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[4];
    private bool canMove = true;
    private bool canJump = true;
    private bool facingRight = true;
    private float horizontal;
    private float lastGrounded = float.NegativeInfinity;
    private float jumpPressed = float.NegativeInfinity;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        body = GetComponent<Rigidbody2D>();
        capsule = GetComponent<Collider2D>();
        groundFilter.SetNormalAngle(45, 135);
        groundFilter.useTriggers = false;
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        horizontal = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            jumpPressed = Time.time;

        bool grounded = body.linearVelocityY <= .1f && capsule.Cast(Vector2.down, groundFilter, groundHits, .08f) > 0;
        if (grounded) lastGrounded = Time.time;

        if (grounded && canMove && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)))
            animator.SetTrigger("Attack");

        animator.SetBool("isJumping", !grounded);
        animator.SetFloat("xVelocity", body.linearVelocityX);
        animator.SetFloat("yVelocity", body.linearVelocityY);
    }

    private void FixedUpdate()
    {
        body.linearVelocityX = canMove ? horizontal * moveSpeed : 0;
        if (canMove && horizontal != 0 && (horizontal > 0) != facingRight)
        {
            facingRight = horizontal > 0;
            transform.rotation = Quaternion.Euler(0, facingRight ? 0 : 180, 0);
        }
        if (canJump && Time.time - lastGrounded <= .09f && Time.time - jumpPressed <= .12f)
        {
            body.linearVelocityY = jumpForce;
            lastGrounded = jumpPressed = float.NegativeInfinity;
        }
    }

    public void PlaceAt(Vector2 position)
    {
        body.position = position;
        body.linearVelocity = Vector2.zero;
        transform.position = position;
        animator.Rebind();
        facingRight = canMove = canJump = true;
        transform.rotation = Quaternion.identity;
        horizontal = 0;
        lastGrounded = jumpPressed = float.NegativeInfinity;
    }

    public void DamageEnemies()
    {
        if (attackpoint == null) return;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(attackpoint.position, attackRadius, whatIsEnemy))
            if (hit.TryGetComponent(out Enemy enemy)) enemy.TakeDamage();
    }

    // These two callbacks are used by the existing attack animation events.
    public void setIsCanMove(bool value) => canMove = value;
    public void setIsCanJump(bool value) => canJump = value;

    private void OnDrawGizmosSelected()
    {
        if (attackpoint != null) Gizmos.DrawWireSphere(attackpoint.position, attackRadius);
    }
}
