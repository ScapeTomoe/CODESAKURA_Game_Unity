using TMPro;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private HealthController player;
    [SerializeField] private HealthController[] enemies;

    // 勝ち負けを表示する文字
    [SerializeField] private TMP_Text resultText;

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

        if (player.IsDead)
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
            ShowResult("VICTORY");
            return;
        }

        Debug.Log("敗北…");
        ShowResult("DEFEAT");

        player.GetComponent<PlayerController>().enabled = false;
        player.GetComponent<AttackController>().enabled = false;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private void ShowResult(string message)
    {
        if (resultText != null)
        {
            resultText.text = message;
        }
    }
}