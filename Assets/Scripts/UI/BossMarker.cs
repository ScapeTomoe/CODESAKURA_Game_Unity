using UnityEngine;

// 「このキャラはボス」という目印。体力バーがこれを見つけて追いかける
[RequireComponent(typeof(HealthController))]
public class BossMarker : MonoBehaviour
{
    [SerializeField] private string bossName = "ボス";

    // ボスが登場したときに知らせる
    public static event System.Action<BossMarker> Spawned;

    public string BossName => bossName;
    public HealthController Health { get; private set; }

    private void Awake()
    {
        Health = GetComponent<HealthController>();
    }

    private void Start()
    {
        Spawned?.Invoke(this);
    }

    // Unityの設定次第で、前の再生の状態が残らないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Spawned = null;
    }
}