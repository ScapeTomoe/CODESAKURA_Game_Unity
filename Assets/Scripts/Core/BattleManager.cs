using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    // パーティー全員の状態を聞く相手
    [SerializeField] private PartyManager party;

    [SerializeField] private HealthController[] enemies;
// 敵を湧かせるスポナー
[SerializeField] private EnemySpawner[] spawners;
    [SerializeField] private TMP_Text resultText;

    [Header("リザルト")]
[SerializeField] private GameObject resultPanel;
// 戦闘が終わってから、リザルトを出すまでの待ち時間(秒)
[SerializeField] private float resultDelay = 1.0f;

// クリアタイムと、倒した敵の数を出すテキスト
[SerializeField] private TMP_Text statsText;

private int killCount;
private float clearTime;
private int earnedMoney;

[Header("報酬")]
// 勝ったときにもらえる、おまけのお金
[SerializeField] private int clearBonus = 50;
[Header("ボタン")]
[SerializeField] private Button retryButton;
// 「もう一回」「リトライ」の文字(勝ち負けで切り替える)
[SerializeField] private TMP_Text retryLabel;
[SerializeField] private Button backButton;
// 「戻る」で開く、編成画面のシーン名
[SerializeField] private string formationSceneName = "SelectScene";
    [Header("BGM")]
    [SerializeField] private BgmPlayer bgm;
    [Header("効果音")]
[SerializeField] private AudioClip victorySound;
[SerializeField] private AudioClip defeatSound;
    private bool battleEnded;
    private void OnEnable()
{
    HealthController.AnyDied += OnAnyDied;
}

private void OnDisable()
{
    HealthController.AnyDied -= OnAnyDied;
}

// 敵が倒れたときだけ、数える
private void OnAnyDied(HealthController who)
{
    if (battleEnded) return;

    if (who.TryGetComponent<EnemyController>(out var enemy))
    {
        killCount++;
        earnedMoney += enemy.RewardMoney;
    }
}
    private void Start()
    {
        spawners = System.Array.FindAll(spawners, s => s != null && s.gameObject.activeInHierarchy);
enemies = System.Array.FindAll(enemies, e => e != null && e.gameObject.activeInHierarchy);
        if (resultText != null)
        {
            resultText.text = "";
        }
        if (resultPanel != null)
    {
        resultPanel.SetActive(false);
    }if (statsText != null)
{
    statsText.text = "";
}if (retryButton != null)
{
    retryButton.onClick.AddListener(Retry);
}
if (backButton != null)
{
    backButton.onClick.AddListener(BackToFormation);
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
// 今のシーンを開き直す(編成は、そのまま残る)
private void Retry()
{
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}

private void BackToFormation()
{
    SceneManager.LoadScene(formationSceneName);
}
    private void EndBattle(bool won)
{
    battleEnded = true;
        if (bgm != null) bgm.FadeOut(1f);
    clearTime = Time.timeSinceLevelLoad;

    // 戦闘が終わったら、敵を湧かせるのをやめる
    foreach (var spawner in spawners)
    {
        if (spawner != null) spawner.enabled = false;
    }
        // 勝ったときだけ、クリアボーナスを足す
    if (won)
    {
        earnedMoney += clearBonus;
        StageProgress.MarkCleared(StageSelection.StageNumber);
    }
    PlayerWallet.Add(earnedMoney);

    // 勝っても負けても、リザルトの間は操作を止める
    party.LockControl();

    // 勝ち負けで、左のボタンの文字を変える
    if (retryLabel != null)
    {
        retryLabel.text = won ? "もう一回" : "リトライ";
    }

    if (won)
    {
        Debug.Log("勝利!");
        Sfx.Play(victorySound);
        ShowResult("VICTORY");
    }
    else
    {
        Debug.Log("敗北…");
        Sfx.Play(defeatSound);
        ShowResult("DEFEAT");
    }
}

    private void ShowResult(string message)
{
    StartCoroutine(ShowResultAfterDelay(message));
}

private IEnumerator ShowResultAfterDelay(string message)
{
    yield return new WaitForSeconds(resultDelay);

    if (resultText != null)
    {
        resultText.text = message;
    }
    if (statsText != null)
    {
        int minutes = (int)(clearTime / 60f);
        float seconds = clearTime % 60f;
        statsText.text =
    $"クリアタイム  {minutes:00}:{seconds:00.0}\n" +
    $"倒した敵  {killCount}\n" +
    $"報酬  +{earnedMoney}\n" +
    $"所持金  {PlayerWallet.Money}";
    }
    if (resultPanel != null)
    {
        resultPanel.SetActive(true);
    }
}
}