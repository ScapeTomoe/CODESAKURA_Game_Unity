using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    // 表示する部分全体(ボスが出るまでは隠しておく)
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text nameText;

    private HealthController target;

    private void Start()
    {
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        BossMarker.Spawned += OnBossSpawned;
    }

    private void OnDisable()
    {
        BossMarker.Spawned -= OnBossSpawned;
    }

    private void OnBossSpawned(BossMarker boss)
    {
        target = boss.Health;
        nameText.text = boss.BossName;
        panel.SetActive(true);
    }

    private void Update()
    {
        if (target == null) return;

        // 倒れたら、バーを消す
        if (target.IsDead)
        {
            panel.SetActive(false);
            target = null;
            return;
        }

        slider.value = (float)target.CurrentHP / target.MaxHP;
    }
}