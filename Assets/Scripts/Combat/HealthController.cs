using UnityEngine;

public class HealthController : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHP = 100;

    [Header("倒れたとき")]
    // オンにすると、倒れたあとにこのオブジェクトが消える
    [SerializeField] private bool destroyOnDeath = false;
    // 倒れてから消えるまでの時間(秒)
    [SerializeField] private float destroyDelay = 0.5f;

    public int CurrentHP { get; private set; }
    public int MaxHP => maxHP;
    public bool IsDead => CurrentHP <= 0;

    private void Awake()
    {
        CurrentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        CurrentHP = Mathf.Max(0, CurrentHP - damage);
        Debug.Log($"{name} が {damage} ダメージ! 残りHP: {CurrentHP}");

        if (IsDead)
        {
            Debug.Log($"{name} は倒れた!");

            if (destroyOnDeath)
            {
                Destroy(gameObject, destroyDelay);
            }
        }
    }

    [ContextMenu("テスト: 10ダメージ")]
    private void TestDamage()
    {
        TakeDamage(10);
    }
}