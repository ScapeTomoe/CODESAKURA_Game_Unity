using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 2f;

    // この距離まで近づいたら止まる
    [SerializeField] private float stopDistance = 1.0f;

    [Header("攻撃")]
    // この距離以内なら攻撃できる(stopDistanceより少し大きくする)
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private int attackDamage = 5;
    // 攻撃の間隔(秒)
    [SerializeField] private float attackInterval = 1.0f;

    private Rigidbody2D rb;
    private HealthController health;
    private IDamageable targetDamageable;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<HealthController>();
    }

    private void Start()
    {
        if (target != null)
        {
            targetDamageable = target.GetComponent<IDamageable>();
        }
    }

    private void FixedUpdate()
    {
        if (target == null || (health != null && health.IsDead))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)target.position - rb.position;
        float distance = toTarget.magnitude;

        // 近づく(止まる距離まで)
        if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = toTarget.normalized * moveSpeed;
        }

        // 攻撃(範囲内で、待ち時間が過ぎていたら)
        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackInterval;
            targetDamageable?.TakeDamage(attackDamage);
        }
    }
}