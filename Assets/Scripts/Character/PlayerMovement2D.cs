using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputReader2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private PlayerInputReader2D inputReader;

    private Vector2 moveInput;
    private Vector2 aimDirection = Vector2.right;

    public Vector2 AimDirection => aimDirection;
    public Vector2 MoveInput => moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputReader = GetComponent<PlayerInputReader2D>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        moveInput = inputReader.ReadMoveInput();
        aimDirection = inputReader.ReadAimDirection(transform.position);

        UpdateFacingVisual();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        Vector2 nextPosition = rb.position + moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(nextPosition);
    }

    private void UpdateFacingVisual()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (aimDirection.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (aimDirection.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
    }
}