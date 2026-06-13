using UnityEngine;

[RequireComponent(typeof(PlayerInputReader2D))]
public class PlayerAttack2D : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float attackOffset = 0.7f;
    [SerializeField] private float attackRadius = 0.45f;
    [SerializeField] private LayerMask targetLayer;

    private PlayerInputReader2D inputReader;

    private float lastAttackTime = -999f;
    private Vector2 lastAimDirection = Vector2.right;

    private void Awake()
    {
        inputReader = GetComponent<PlayerInputReader2D>();
    }

    private void Update()
    {
        lastAimDirection = inputReader.ReadAimDirection(transform.position);

        if (inputReader.WasPrimaryAttackPressedThisFrame())
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown)
        {
            return;
        }

        lastAttackTime = Time.time;
        Attack();
    }

    private void Attack()
    {
        Vector2 attackCenter = (Vector2)transform.position + lastAimDirection * attackOffset;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackCenter,
            attackRadius,
            targetLayer
        );

        Debug.Log($"[PlayerAttack2D] 공격 실행. 감지된 대상 수: {hits.Length}");

        foreach (Collider2D hit in hits)
        {
            Damageable damageable = hit.GetComponent<Damageable>();

            if (damageable == null)
            {
                damageable = hit.GetComponentInParent<Damageable>();
            }

            if (damageable == null)
            {
                continue;
            }

            damageable.TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 direction = lastAimDirection;

        if (direction.sqrMagnitude <= 0.0001f)
        {
            direction = Vector2.right;
        }

        Vector2 attackCenter = (Vector2)transform.position + direction.normalized * attackOffset;

        Gizmos.DrawWireSphere(attackCenter, attackRadius);
    }
}