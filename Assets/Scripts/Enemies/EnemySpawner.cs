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
    // 全部で何体出すか
    [SerializeField] private int totalCount = 5;
    // 何秒ごとに1体出すか
    [SerializeField] private float interval = 3f;
    // 起動してから、最初の1体が出るまでの秒数
    [SerializeField] private float startDelay = 1f;

    [Header("起動条件(両方空なら、最初から起動)")]
    // このスポナーが全滅したら、自分も起動する
    [SerializeField] private EnemySpawner startAfterCleared;
    // このスポナーが起動したら、自分も起動する
    [SerializeField] private EnemySpawner startAfterStarted;

    private readonly List<HealthController> spawned =
        new List<HealthController>();
    private int spawnedCount;
    private float nextSpawnTime;

    // 起動済みか(一度起動したら、ずっとtrue)
    public bool IsStarted { get; private set; }

    // 全部出し終えて、出した敵が全員倒れているか
    public bool IsCleared
    {
        get
        {
            if (spawnedCount < totalCount) return false;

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
        // まだ起動していないなら、起動条件を満たしたか見る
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

    // 起動条件を、全部満たしているか(条件が空なら、満たしている扱い)
    private bool CanStart()
    {
        if (startAfterCleared != null && !startAfterCleared.IsCleared)
        {
            return false;
        }
        if (startAfterStarted != null && !startAfterStarted.IsStarted)
        {
            return false;
        }
        return true;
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
        if (startAfterCleared == this || startAfterStarted == this)
        {
            Debug.LogWarning($"{name}: 自分自身は起動条件にできません");
        }
    }

    // シーン画面で、湧く場所と、起動条件のつながりが見えるようにする
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        // 黄色の線: 全滅したら起動 / 水色の線: 起動したら起動
        if (startAfterCleared != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(
                startAfterCleared.transform.position, transform.position);
        }
        if (startAfterStarted != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(
                startAfterStarted.transform.position, transform.position);
        }
    }
}