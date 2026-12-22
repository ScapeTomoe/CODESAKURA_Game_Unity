using System.Collections;
using TMPro;
using UnityEngine;

// ボスが登場したら、ゲームを止めて「WARNING」を見せる
public class BossIntro : MonoBehaviour
{
    // 演出の見た目全体(ふだんは隠しておく)
    [SerializeField] private GameObject warningPanel;
    // 点滅させるための部品(panelに付ける)
    [SerializeField] private CanvasGroup warningGroup;
    // ボスの名前を出す文字
    [SerializeField] private TMP_Text subText;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private AudioClip warningSound;

    [Header("演出の長さと強さ")]
    [SerializeField] private float duration = 2.5f;
    [SerializeField] private float shakeStrength = 0.15f;
    [SerializeField] private float blinkSpeed = 2f;

    private bool paused;

    private void Start()
    {
        warningPanel.SetActive(false);
    }

    private void OnEnable()
    {
        BossMarker.Spawned += OnBossSpawned;
    }

    private void OnDisable()
    {
        BossMarker.Spawned -= OnBossSpawned;
        RestoreTime();
    }

    private void OnBossSpawned(BossMarker boss)
    {
        StartCoroutine(Play(boss.BossName));
    }

    private IEnumerator Play(string bossName)
    {
        // ゲームを止める(このあとの時間は、止まっていても進む時間で数える)
        paused = true;
        Time.timeScale = 0f;

        warningPanel.SetActive(true);
        if (subText != null) subText.text = bossName;
        if (warningSound != null) Sfx.Play(warningSound);
        if (cameraShake != null) cameraShake.Shake(duration, shakeStrength);

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            // 明るい・暗いを繰り返す
            if (warningGroup != null)
            {
                warningGroup.alpha =
                    Mathf.Lerp(0.3f, 1f, Mathf.PingPong(t * blinkSpeed, 1f));
            }
            yield return null;
        }

        warningPanel.SetActive(false);
        RestoreTime();
    }

    // ゲームを動かす(シーンが切り替わっても止まったままにならないように)
    private void RestoreTime()
    {
        if (!paused) return;

        Time.timeScale = 1f;
        paused = false;
    }
}