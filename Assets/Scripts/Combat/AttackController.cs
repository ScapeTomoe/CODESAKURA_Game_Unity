using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class AttackController : MonoBehaviour
{
    [SerializeField] private Collider2D attackHitbox;
    [SerializeField] private float hitboxDistance = 1.2f;

    // データがないときに使う値
    [SerializeField] private int fallbackAttack = 10;
    [SerializeField] private float fallbackAttackSpeed = 1f;

    [Header("通常攻撃(Jキー)")]
    // ダメージ = 攻撃力 × この倍率
    [SerializeField] private float normalMultiplier = 1f;
    [SerializeField] private float normalInterval = 0.4f;
    [SerializeField] private float normalGauge = 8f;

    [Header("強化攻撃(Kキー)")]
    [SerializeField] private float strongMultiplier = 3f;
    [SerializeField] private float strongInterval = 1.0f;
    [SerializeField] private float strongRangeScale = 1.6f;
    [SerializeField] private float strongGauge = 20f;

    private PlayerController player;
    private UltimateGauge gauge;
    private Vector3 baseHitboxScale;
    private float nextAttackTime;
    // 直前の攻撃の待ち時間(アイコンの表示用)
private float currentInterval;

// 次に攻撃できるまでの残り割合(0なら使える、1なら撃った直後)
public float CooldownRatio =>
    currentInterval <= 0f
        ? 0f
        : Mathf.Clamp01((nextAttackTime - Time.time) / currentInterval);
    private readonly List<Collider2D> results = new List<Collider2D>();

    private int AttackPower =>
    player.Data != null ? player.Data.EffectiveAttack : fallbackAttack;

    private float AttackSpeed =>
        player.Data != null ? player.Data.attackSpeed : fallbackAttackSpeed;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        gauge = GetComponent<UltimateGauge>();
        baseHitboxScale = attackHitbox.transform.localScale;
    }

    private void Update()
    {
        UpdateHitboxDirection();

        var kb = Keyboard.current;
        if (kb == null) return;
        if (Time.time < nextAttackTime) return;

        if (kb.jKey.wasPressedThisFrame)
{
    currentInterval = normalInterval / AttackSpeed;
    nextAttackTime = Time.time + currentInterval;
    Attack(normalMultiplier, 1f, normalGauge);
}
else if (kb.kKey.wasPressedThisFrame)
{
    currentInterval = strongInterval / AttackSpeed;
    nextAttackTime = Time.time + currentInterval;
    Debug.Log("強化攻撃!");
    Attack(strongMultiplier, strongRangeScale, strongGauge);
}
    }

    private void UpdateHitboxDirection()
    {
        Vector2 f = player.Facing;
        attackHitbox.transform.localPosition = f * hitboxDistance;

        float angle = Mathf.Atan2(f.y, f.x) * Mathf.Rad2Deg;
        attackHitbox.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Attack(float multiplier, float rangeScale, float gaugeGain)
    {
         // 攻撃音(当たっても外れても鳴らす)
    if (player.Data != null)
    {
        Sfx.Play(player.Data.attackSound);
    }

        int damage = Mathf.RoundToInt(AttackPower * multiplier);

        attackHitbox.transform.localScale = baseHitboxScale * rangeScale;
        Physics2D.SyncTransforms();

        attackHitbox.Overlap(ContactFilter2D.noFilter, results);

        foreach (var col in results)
{
    // 仲間(パーティーのキャラ)と自分には当てない
    if (col.GetComponentInParent<PlayerController>() != null) continue;

    if (col.TryGetComponent<IDamageable>(out var target))
    {
        target.TakeDamage(damage);
        gauge?.Add(gaugeGain);
    }
}

        attackHitbox.transform.localScale = baseHitboxScale;
    }
}