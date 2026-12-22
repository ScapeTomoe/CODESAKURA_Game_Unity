using UnityEngine;

public class HealthController : MonoBehaviour, IDamageable
{
    // キャラのデータ(あれば、HPはここから読む。敵などは空のままでよい)
    [SerializeField] private CharacterData characterData;

    // データがないときに使うHP
    [SerializeField] private int maxHP = 100;

    [Header("倒れたとき")]
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float destroyDelay = 0.5f;
        [Header("効果音")]
    [SerializeField] private AudioClip downSound;
    public int CurrentHP { get; private set; }
    public bool IsDead => CurrentHP <= 0;
    // 誰かが倒れたときに知らせる(戦闘の集計用)
public static event System.Action<HealthController> AnyDied;
// Unityの設定次第で、前の再生の状態が残らないようにする
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
private static void ResetStatics()
{
    AnyDied = null;
}
    // データがあればその値、なければInspectorの値
    public int MaxHP =>
    characterData != null ? characterData.EffectiveMaxHP : maxHP;

    private void Awake()
    {
        CurrentHP = MaxHP;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        CurrentHP = Mathf.Max(0, CurrentHP - damage);
        Debug.Log($"{name} が {damage} ダメージ! 残りHP: {CurrentHP}");

                if (IsDead)
        {
            Debug.Log($"{name} は倒れた!");
            if (downSound != null) Sfx.Play(downSound);
            AnyDied?.Invoke(this);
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