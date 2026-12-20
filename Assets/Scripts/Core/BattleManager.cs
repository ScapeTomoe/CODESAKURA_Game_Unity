using TMPro;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    // パーティー全員の状態を聞く相手
    [SerializeField] private PartyManager party;

    [SerializeField] private HealthController[] enemies;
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
        if (enemies.Length == 0) return false;

        foreach (var enemy in enemies)
        {
            if (enemy != null && !enemy.IsDead)
            {
                return false;
            }
        }
        return true;
    }

    private void EndBattle(bool won)
{
    battleEnded = true;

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