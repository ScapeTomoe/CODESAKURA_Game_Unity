using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// ボスの特別な攻撃。「突進」と「薙ぎ払い」を交互に使い、HPが減ると強化される
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(HealthController))]
public class BossAttack : MonoBehaviour
{
    [Header("共通")]
    // 次の攻撃まで、何秒あけるか
    [FormerlySerializedAs("chargeInterval")]
    [SerializeField] private float attackInterval = 6f;
        [Header("効果音")]
    [SerializeField] private AudioClip skillSound;
    [Header("突進")]
    // 予告(赤く光る)の時間。この間に逃げられる
    [SerializeField] private float windupTime = 1.0f;
    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float chargeDuration = 0.6f;
    [SerializeField] private int chargeDamage = 15;
    // 突進の当たり判定の半径
    [SerializeField] private float hitRadius = 1.0f;
    [SerializeField] private Color windupColor = new Color(1f, 0.3f, 0.3f);

    [Header("薙ぎ払い")]
    // 予告の時間。内側の輪が広がりきったら攻撃
    [SerializeField] private float sweepWindupTime = 1.5f;
    // 攻撃範囲の半径
    [SerializeField] private float sweepRadius = 3f;
    [SerializeField] private int sweepDamage = 20;
    [SerializeField] private Color sweepColor = new Color(1f, 0.6f, 0.2f);

    [Header("強化(HPが減ったとき)")]
    // HPがこの割合以下になったら強化(0.5 = 半分)
    [SerializeField, Range(0.05f, 0.95f)] private float enrageHpRatio = 0.5f;
    // 攻撃の間隔にかける倍率(小さいほど、よく攻撃する)
    [SerializeField] private float enragedIntervalScale = 0.6f;
    // 予告の時間にかける倍率(小さいほど、避けにくい)
    [SerializeField] private float enragedWindupScale = 0.8f;
    // 突進の速さにかける倍率
    [SerializeField] private float enragedSpeedScale = 1.3f;
    // ダメージにかける倍率
    [SerializeField] private float enragedDamageScale = 1.5f;
    // 薙ぎ払いの範囲にかける倍率
    [SerializeField] private float enragedSweepScale = 1.3f;
    // 強化後は、突進を2連続で行う
    [SerializeField] private bool doubleChargeWhenEnraged = true;
    // 強化後の見た目(元の色にかける。赤みを帯びる)
    [SerializeField] private Color enragedTint = new Color(1f, 0.6f, 0.6f);

    private Rigidbody2D rb;
    private EnemyController enemy;
    private HealthController health;
    private SpriteRenderer sprite;
    private Color originalColor;
    private Color baseColor;

    private LineRenderer ringOuter;
    private LineRenderer ringInner;

    private bool enraged;
    private bool attacking;

    // 強化中かどうかで、数値を切り替える
    private float Interval =>
        enraged ? attackInterval * enragedIntervalScale : attackInterval;
    private float WindupScale => enraged ? enragedWindupScale : 1f;
    private float SpeedScale => enraged ? enragedSpeedScale : 1f;
    private float DamageScale => enraged ? enragedDamageScale : 1f;
    private float SweepScale => enraged ? enragedSweepScale : 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy = GetComponent<EnemyController>();
        health = GetComponent<HealthController>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
        {
            originalColor = sprite.color;
            baseColor = originalColor;
        }
    }

    private void Start()
    {
        StartCoroutine(AttackLoop());
    }

    private void Update()
    {
        if (enraged || health.IsDead) return;

        if (health.CurrentHP <= health.MaxHP * enrageHpRatio)
        {
            EnterEnraged();
        }
    }

    private void OnDestroy()
    {
        DestroyRings();
    }

    // 強化に入る(一度だけ)
    private void EnterEnraged()
    {
        enraged = true;
        baseColor = originalColor * enragedTint;

        // 攻撃中でなければ、すぐ色を変える(攻撃中は、終わったときに変わる)
        if (!attacking && sprite != null)
        {
            sprite.color = baseColor;
        }
        Debug.Log($"{name} が強化された!");
    }

    private IEnumerator AttackLoop()
    {
        int count = 0;

        while (!health.IsDead)
        {
            yield return new WaitForSeconds(Interval);
            if (health.IsDead) yield break;

            if (enemy.Party == null) continue;
            if (FindNearestMember() == null) continue;

            // 偶数回目は突進、奇数回目は薙ぎ払い
            if (count % 2 == 0)
            {
                yield return Charge();

                // 強化後は、少し間をおいて、もう一度突進
                if (enraged && doubleChargeWhenEnraged && !health.IsDead)
                {
                    yield return new WaitForSeconds(0.5f);
                    if (FindNearestMember() != null)
                    {
                        yield return Charge();
                    }
                }
            }
            else
            {
                yield return Sweep();
            }
            count++;
        }
    }

    // ---------- 突進 ----------
    private IEnumerator Charge()
    {
        attacking = true;

        // 攻撃の間は、通常の追いかけを止める
        enemy.enabled = false;
        rb.linearVelocity = Vector2.zero;

        // 予告: 赤く光る
        if (sprite != null) sprite.color = windupColor;
        yield return new WaitForSeconds(windupTime * WindupScale);

        Transform target = FindNearestMember();
        if (health.IsDead || target == null)
        {
            EndAttack();
            yield break;
        }

        // 向きは、予告が終わった時点で決める(だから、避けられる)
        Vector2 direction =
            ((Vector2)target.position - rb.position).normalized;
        var alreadyHit = new HashSet<Transform>();
        int damage = Mathf.RoundToInt(chargeDamage * DamageScale);

        float endTime = Time.time + chargeDuration;
                if (skillSound != null) Sfx.Play(skillSound);
        while (Time.time < endTime && !health.IsDead)
        {
            rb.linearVelocity = direction * (chargeSpeed * SpeedScale);
            DamageMembersInRange(alreadyHit, hitRadius, damage);
            yield return new WaitForFixedUpdate();
        }

        EndAttack();
    }

    // ---------- 薙ぎ払い ----------
    private IEnumerator Sweep()
    {
        attacking = true;

        enemy.enabled = false;
        rb.linearVelocity = Vector2.zero;

        if (sprite != null) sprite.color = sweepColor;

        float radius = sweepRadius * SweepScale;
        float windup = sweepWindupTime * WindupScale;

        // 外側: 攻撃範囲 / 内側: 時間とともに広がる
        ringOuter = CreateRing(new Color(1f, 0.2f, 0.2f, 0.9f), 0.1f);
        ringInner = CreateRing(new Color(1f, 0.6f, 0.2f, 0.9f), 0.15f);
        SetRing(ringOuter, radius);

        float t = 0f;
        while (t < windup && !health.IsDead)
        {
            t += Time.deltaTime;
            SetRing(ringInner, Mathf.Lerp(0f, radius, t / windup));
            yield return null;
        }

        DestroyRings();

        if (!health.IsDead)
        {
                        if (skillSound != null) Sfx.Play(skillSound);
            int damage = Mathf.RoundToInt(sweepDamage * DamageScale);
            DamageMembersInRange(new HashSet<Transform>(), radius, damage);
            // 攻撃したあと、ほんの少し固まる
            yield return new WaitForSeconds(0.3f);
        }

        EndAttack();
    }

    private void EndAttack()
    {
        attacking = false;
        rb.linearVelocity = Vector2.zero;
        if (sprite != null) sprite.color = baseColor;
        enemy.enabled = true;
    }

    // ---------- ダメージと探索 ----------
    // 範囲内の仲間に、alreadyHitに入っていない人だけダメージ
    private void DamageMembersInRange(
        HashSet<Transform> alreadyHit, float radius, int damage)
    {
        foreach (var m in enemy.Party.Members)
        {
            var h = m.GetComponent<HealthController>();
            if (h == null || h.IsDead) continue;
            if (alreadyHit.Contains(m.transform)) continue;

            float d = Vector2.Distance(rb.position, m.transform.position);
            if (d > radius) continue;

            alreadyHit.Add(m.transform);
            if (m.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(damage);
            }
        }
    }

    private Transform FindNearestMember()
    {
        Transform nearest = null;
        float best = float.MaxValue;

        foreach (var m in enemy.Party.Members)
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

    // ---------- 範囲の輪(コードで描く) ----------
    private LineRenderer CreateRing(Color color, float width)
    {
        var go = new GameObject("BossRing");
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = 48;
        lr.startWidth = width;
        lr.endWidth = width;
        lr.startColor = color;
        lr.endColor = color;

        if (sprite != null)
        {
            // ボスと同じ材質・描画順にして、見えなくならないようにする
            lr.sharedMaterial = sprite.sharedMaterial;
            lr.sortingLayerID = sprite.sortingLayerID;
            lr.sortingOrder = sprite.sortingOrder + 1;
        }

        SetRing(lr, 0f);
        return lr;
    }

    // 輪を、ボスの今の位置を中心に、半径radiusの円にする
    private void SetRing(LineRenderer lr, float radius)
    {
        int n = lr.positionCount;
        Vector3 center = transform.position;

        for (int i = 0; i < n; i++)
        {
            float angle = i * Mathf.PI * 2f / n;
            lr.SetPosition(i, center +
                new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
        }
    }

    private void DestroyRings()
    {
        if (ringOuter != null) Destroy(ringOuter.gameObject);
        if (ringInner != null) Destroy(ringInner.gameObject);
        ringOuter = null;
        ringInner = null;
    }
}