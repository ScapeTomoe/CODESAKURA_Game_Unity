using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class AttackController : MonoBehaviour
{
    [SerializeField] private Collider2D attackHitbox;
    [SerializeField] private float hitboxDistance = 1.2f;

    [Header("通常攻撃(Jキー)")]
    [SerializeField] private int normalDamage = 10;
    [SerializeField] private float normalInterval = 0.4f;
    // 1回当てるたびに溜まるゲージ量
    [SerializeField] private float normalGauge = 8f;

    [Header("強化攻撃(Kキー)")]
    [SerializeField] private int strongDamage = 30;
    [SerializeField] private float strongInterval = 1.0f;
    [SerializeField] private float strongRangeScale = 1.6f;
    [SerializeField] private float strongGauge = 20f;

    private PlayerController player;
    private UltimateGauge gauge;
    private Vector3 baseHitboxScale;
    private float nextAttackTime;
    private readonly List<Collider2D> results = new List<Collider2D>();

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
            nextAttackTime = Time.time + normalInterval;
            Attack(normalDamage, 1f, normalGauge);
        }
        else if (kb.kKey.wasPressedThisFrame)
        {
            nextAttackTime = Time.time + strongInterval;
            Debug.Log("強化攻撃!");
            Attack(strongDamage, strongRangeScale, strongGauge);
        }
    }

    private void UpdateHitboxDirection()
    {
        Vector2 f = player.Facing;
        attackHitbox.transform.localPosition = f * hitboxDistance;

        float angle = Mathf.Atan2(f.y, f.x) * Mathf.Rad2Deg;
        attackHitbox.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Attack(int damage, float rangeScale, float gaugeGain)
    {
        attackHitbox.transform.localScale = baseHitboxScale * rangeScale;
        Physics2D.SyncTransforms();

        attackHitbox.Overlap(ContactFilter2D.noFilter, results);

        foreach (var col in results)
        {
            if (col.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);

                // 当てた相手ごとにゲージが溜まる
                gauge?.Add(gaugeGain);
            }
        }

        attackHitbox.transform.localScale = baseHitboxScale;
    }
}