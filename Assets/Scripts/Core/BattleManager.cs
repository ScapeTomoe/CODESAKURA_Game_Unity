using TMPro;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    // パーティー全員の状態を聞く相手
    [SerializeField] private PartyManager party;

    [SerializeField] private HealthController[] enemies;
// 敵を湧かせるスポナー
[SerializeField] private EnemySpawner[] spawners;
    [SerializeField] private TMP_Text resultText;
    [Header("効果音")]
[SerializeField] private AudioClip victorySound;
[SerializeField] private AudioClip defeatSound;
    private bool battleEnded;

    private void Start()
    {
        if (resultText != null)
        {
            resultText.text = "";
        }
    }

    private void Update()
    {
        if (battleEnded) return;

        // 仕様書5.3: 全員戦闘不能で失敗
        if (party.AllDead)
        {
            EndBattle(false);
        }
        else if (AllEnemiesDefeated())
        {
            EndBattle(true);
        }
    }

   private bool AllEnemiesDefeated()
{
    // 倒す相手が1つもないときは、勝ちにしない
    if (enemies.Length == 0 && spawners.Length == 0) return false;

    foreach (var enemy in enemies)
    {
        if (enemy != null && !enemy.IsDead)
        {
            return false;
        }
    }

    // スポナーが全部出し終えて、出した敵が全員倒れているか
    foreach (var spawner in spawners)
    {
        if (spawner != null && !spawner.IsCleared)
        {
            return false;
        }
    }
    return true;
}

    private void EndBattle(bool won)
{
    battleEnded = true;

    // 戦闘が終わったら、敵を湧かせるのをやめる
    foreach (var spawner in spawners)
    {
        if (spawner != null) spawner.enabled = false;
    }

    if (won)
    {
        Debug.Log("勝利!");
        Sfx.Play(victorySound);
        ShowResult("VICTORY");
        return;
    }

    Debug.Log("敗北…");
    Sfx.Play(defeatSound);
    ShowResult("DEFEAT");
    party.LockControl();
}

    private void ShowResult(string message)
    {
        if (resultText != null)
        {
            resultText.text = message;
        }
    }
}