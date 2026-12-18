using UnityEngine;

public class UltimateGauge : MonoBehaviour
{
    [SerializeField] private float maxGauge = 100f;

    public float Current { get; private set; }
    public float Max => maxGauge;
    public bool IsFull => Current >= maxGauge;

    public void Add(float amount)
    {
        bool wasFull = IsFull;
        Current = Mathf.Min(maxGauge, Current + amount);

        if (!wasFull && IsFull)
        {
            Debug.Log("必殺技ゲージ満タン!");
        }
    }

    // 必殺技を撃ったあとに空にする
    public void ResetGauge()
    {
        Current = 0f;
    }

    // Inspectorから手動で溜めて試すためのテスト用
    [ContextMenu("テスト: +25")]
    private void TestAdd()
    {
        Add(25f);
    }
}