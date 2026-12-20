using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(UltimateGauge))]
public class UltimateAttack : MonoBehaviour
{
    [SerializeField] private int damage = 60;

    // 和葉を中心にした、必殺技の届く半径
    [SerializeField] private float radius = 3f;

    private UltimateGauge gauge;
    private HealthController health;

    private void Awake()
    {
        gauge = GetComponent<UltimateGauge>();
        health = GetComponent<HealthController>();
    }

    private void Update()
    {
        // 倒れているときは使えない
        if (health != null && health.IsDead) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        // 仕様書5.2: Rキーで必殺技
        if (kb.rKey.wasPressedThisFrame)
        {
            if (gauge.IsFull)
            {
                Fire();
            }
            else
            {
                Debug.Log("ゲージが足りない!");
            }
        }
    }

    private void Fire()
    {
        Debug.Log("ギガトンアタック!!");
        gauge.ResetGauge();

        // 円の範囲に重なっているコライダーを全部集める
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (var col in hits)
        {
            // 自分自身には当てない
            // 仲間(パーティーのキャラ)と自分には当てない
if (col.GetComponentInParent<PlayerController>() != null) continue;
            if (col.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);
            }
        }
    }

    // シーン画面で、必殺技の範囲を円で見えるようにする
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}