using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerController))]
public class AllyAI : MonoBehaviour
{
    [SerializeField] private PartyManager party;

    [Header("ついていく")]
    // この距離より離れたら、ついていく
    [SerializeField] private float followDistance = 2f;

    [Header("戦闘")]
    // この距離以内の敵を見つけたら、戦いに行く
    [SerializeField] private float aggroRange = 5f;
    // 操作キャラからこの距離より離れたら、戦いをやめて戻る
    [SerializeField] private float maxLeashDistance = 8f;
    // この距離まで近づいたら、殴る
    [SerializeField] private float attackRange = 1.3f;
    // 攻撃の間隔(秒)。攻撃速度が高いほど短くなる
    [SerializeField] private float attackInterval = 0.8f;
    [SerializeField] private float soundVolume = 0.5f;
    private Rigidbody2D rb;
    private PlayerController player;
    private HealthController health;

    private HealthController targetEnemy;
    private float nextSearchTime;
    private float nextAttackTime;

    private int AttackPower =>
    player.Data != null ? player.Data.EffectiveAttack : 10;
    private float AttackSpeed =>
        player.Data != null ? player.Data.attackSpeed : 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<PlayerController>();
        health = GetComponent<HealthController>();
    }

    private void FixedUpdate()
    {
        if (party == null || health.IsDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        GameObject leader = party.CurrentMember;

        // 自分が操作キャラなら、何もしない
        if (leader == gameObject)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 敵探しは毎フレームでなく、0.3秒に1回
        if (Time.time >= nextSearchTime)
        {
            nextSearchTime = Time.time + 0.3f;
            targetEnemy = FindNearestEnemy();
        }

        float distToLeader =
            Vector2.Distance(transform.position, leader.transform.position);

        bool canFight = targetEnemy != null
                        && !targetEnemy.IsDead
                        && distToLeader <= maxLeashDistance;

        if (canFight)
        {
            FightEnemy();
        }
        else
        {
            FollowLeader(leader);
        }
    }

    private void FollowLeader(GameObject leader)
    {
        Vector2 toLeader = (Vector2)leader.transform.position - rb.position;

        if (toLeader.magnitude > followDistance)
        {
            rb.linearVelocity = toLeader.normalized * player.MoveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void FightEnemy()
    {
        Vector2 toEnemy =
            (Vector2)targetEnemy.transform.position - rb.position;

        if (toEnemy.magnitude > attackRange)
        {
            // 敵に近づく
            rb.linearVelocity = toEnemy.normalized * player.MoveSpeed;
            return;
        }

        // 殴れる距離なので、止まって攻撃する
        rb.linearVelocity = Vector2.zero;

        if (Time.time >= nextAttackTime)
{
    nextAttackTime = Time.time + attackInterval / AttackSpeed;
    targetEnemy.TakeDamage(AttackPower);

    if (player.Data != null)
    {
        Sfx.Play(player.Data.attackSound, soundVolume);
    }
}
    }

    // 近くにいる、生きている敵のうち、一番近いものを探す
    private HealthController FindNearestEnemy()
    {
        HealthController nearest = null;
        float best = aggroRange;

        foreach (var enemy in FindObjectsByType<EnemyController>(
                     FindObjectsSortMode.None))
        {
            var h = enemy.GetComponent<HealthController>();
            if (h == null || h.IsDead) continue;

            float d = Vector2.Distance(
                transform.position, enemy.transform.position);
            if (d <= best)
            {
                best = d;
                nearest = h;
            }
        }
        return nearest;
    }
}