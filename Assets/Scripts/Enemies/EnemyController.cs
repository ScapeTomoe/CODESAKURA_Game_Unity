using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    // 誰を追いかけるかは、パーティー管理に聞く
    [SerializeField] private PartyManager party;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stopDistance = 1.0f;

    [Header("攻撃")]
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private float attackInterval = 1.0f;

    private Rigidbody2D rb;
    private HealthController health;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<HealthController>();
    }

    private void FixedUpdate()
    {
        if (party == null || (health != null && health.IsDead))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 今操作しているキャラを、追いかける相手にする
        Transform target = party.CurrentMember.transform;

        Vector2 toTarget = (Vector2)target.position - rb.position;
        float distance = toTarget.magnitude;

        if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = toTarget.normalized * moveSpeed;
        }

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackInterval;

            if (target.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(attackDamage);
            }
        }
    }
}