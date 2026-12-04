using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyJump : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpForce = 6f;
    public float jumpInterval = 1.5f;

    [Header("Hop Patrol (Opsional, isi 0 jika lompat di tempat)")]
    public float horizontalSpeed = 2f;
    public float patrolDistance = 3f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private bool isGrounded = false;
    private bool movingRight = true;
    private float jumpTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        startPosition = transform.position;
        jumpTimer = jumpInterval;
    }

    void Update()
    {
        if (!isGrounded) return;

        jumpTimer -= Time.deltaTime;
        if (jumpTimer <= 0f)
        {
            Jump();
            jumpTimer = jumpInterval;
        }
    }

    void Jump()
    {
        float moveX = 0f;

        if (horizontalSpeed > 0f && patrolDistance > 0f)
        {
            if (movingRight && transform.position.x >= startPosition.x + patrolDistance)
            {
                movingRight = false;
                Flip();
            }
            else if (!movingRight && transform.position.x <= startPosition.x - patrolDistance)
            {
                movingRight = true;
                Flip();
            }

            moveX = movingRight ? horizontalSpeed : -horizontalSpeed;
        }

        rb.linearVelocity = new Vector2(moveX, jumpForce);
        isGrounded = false;
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;

            // Hentikan luncuran horizontal saat mendarat agar tidak licin
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
