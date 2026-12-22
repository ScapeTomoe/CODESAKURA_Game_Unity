using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    // 誰を追いかけるかは、パーティー管理に聞く
    [SerializeField] private PartyManager party;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stopDistance = 1.0f;
        [Header("効果音")]
    [SerializeField] private AudioClip attackSound;
    [Header("攻撃")]
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private float attackInterval = 1.0f;
    [Header("報酬")]
// この敵を倒したときにもらえるお金
[SerializeField] private int rewardMoney = 10;
public int RewardMoney => rewardMoney;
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

        
        // 一番近い、生きているパーティーメンバーを狙う
        Transform target = FindNearestMember();
        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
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
                if (attackSound != null) Sfx.Play(attackSound);
                damageable.TakeDamage(attackDamage);
            }
        }
    }
    public PartyManager Party => party;
    // スポナーから、追いかける相手(パーティー管理)を教えてもらう
public void SetParty(PartyManager value)
{
    party = value;
}

    private Transform FindNearestMember()
{
    Transform nearest = null;
    float best = float.MaxValue;

    foreach (var m in party.Members)
    {
        var h = m.GetComponent<HealthController>();
        if (h == null || h.IsDead) continue;

        float d = Vector2.Distance(rb.position, m.transform.position);
        if (d < best)
        {
            best = d;
            nearest = m.transform;
        }
    }
    return nearest;
}
}