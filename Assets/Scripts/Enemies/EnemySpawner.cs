using System.Collections.Generic;
using UnityEngine;

// 決まった場所から、決まった種類の敵を、一定間隔で、決まった数だけ出す
public class EnemySpawner : MonoBehaviour
{
    // 出す敵のプレハブ(敵のステータスはプレハブ側に持たせる)
    [SerializeField] private GameObject enemyPrefab;

    // 敵が追いかける相手を知るために、パーティー管理を渡す
    [SerializeField] private PartyManager party;

    [Header("湧かせ方")]
    [SerializeField] private int totalCount = 5;
    [SerializeField] private float interval = 3f;
    // 起動してから、最初の1体が出るまでの秒数
    [SerializeField] private float startDelay = 1f;

    [Header("起動条件(設定したものを全部満たしたら起動)")]
    // ここに入れたスポナーが、全部停止(全滅)したら
    [SerializeField] private EnemySpawner[] startAfterCleared = new EnemySpawner[0];
    // ここに入れたスポナーが、全部起動したら
    [SerializeField] private EnemySpawner[] startAfterStarted = new EnemySpawner[0];
    // バトル開始から、この秒数がたったら(0なら待たない)
    [SerializeField] private float startAfterSeconds = 0f;

    [Header("停止条件(どれか1つでも停止したら停止)")]
    [SerializeField] private EnemySpawner[] stopWhenCleared = new EnemySpawner[0];

    private readonly List<HealthController> spawned =
        new List<HealthController>();
    private int spawnedCount;
    private float nextSpawnTime;

    public bool IsStarted { get; private set; }

    // 停止条件で、湧かせるのをやめたか
    public bool IsStopped { get; private set; }

    // もう敵が増えず、出した敵が全員倒れているか
    public bool IsCleared
    {
        get
        {
            if (!IsStopped && spawnedCount < totalCount) return false;

            foreach (var h in spawned)
            {
                // Destroyされた敵は null になる(倒れた扱い)
                if (h != null && !h.IsDead) return false;
            }
            return true;
        }
    }

    private void Update()
    {
        if (IsStopped) return;

        // 停止は、起動より優先する
        if (ShouldStop())
        {
            IsStopped = true;
            Debug.Log($"スポナー {name} が停止");
            return;
        }

        if (!IsStarted)
        {
            if (!CanStart()) return;

            IsStarted = true;
            nextSpawnTime = Time.time + startDelay;
            Debug.Log($"スポナー {name} が起動");
        }

        if (spawnedCount >= totalCount) return;
        if (Time.time < nextSpawnTime) return;

        Spawn();
        nextSpawnTime = Time.time + interval;
    }

    private bool CanStart()
    {
        if (Time.timeSinceLevelLoad < startAfterSeconds) return false;

        foreach (var s in startAfterCleared)
        {
            if (s != null && !s.IsCleared) return false;
        }
        foreach (var s in startAfterStarted)
        {
            if (s != null && !s.IsStarted) return false;
        }
        return true;
    }

    private bool ShouldStop()
    {
        foreach (var s in stopWhenCleared)
        {
            if (s != null && s.IsCleared) return true;
        }
        return false;
    }

    private void Spawn()
    {
        GameObject obj = Instantiate(
            enemyPrefab, transform.position, Quaternion.identity);

        // プレハブはシーン上のものを覚えておけないので、ここで教える
        if (obj.TryGetComponent<EnemyController>(out var enemy))
        {
            enemy.SetParty(party);
        }

        if (obj.TryGetComponent<HealthController>(out var health))
        {
            spawned.Add(health);
        }

        spawnedCount++;
        Debug.Log($"{name}: 敵が湧いた ({spawnedCount}/{totalCount})");
    }

    // 自分自身を条件にしてしまった間違いに気づけるようにする
    private void OnValidate()
    {
        if (System.Array.IndexOf(startAfterCleared, this) >= 0 ||
            System.Array.IndexOf(startAfterStarted, this) >= 0 ||
            System.Array.IndexOf(stopWhenCleared, this) >= 0)
        {
            Debug.LogWarning($"{name}: 自分自身は条件にできません");
        }
    }

    // 黄: 全滅で起動 / 水色: 起動で起動 / 紫: 全滅で停止
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        DrawLines(startAfterCleared, Color.yellow);
        DrawLines(startAfterStarted, Color.cyan);
        DrawLines(stopWhenCleared, Color.magenta);
    }

    private void DrawLines(EnemySpawner[] sources, Color color)
    {
        Gizmos.color = color;
        foreach (var s in sources)
        {
            if (s != null)
            {
                Gizmos.DrawLine(s.transform.position, transform.position);
            }
        }
    }
}