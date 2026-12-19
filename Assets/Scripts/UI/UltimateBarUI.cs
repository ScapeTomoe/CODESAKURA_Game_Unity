using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class UltimateBarUI : MonoBehaviour
{
    [SerializeField] private UltimateGauge target;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        Refresh();
    }

    public void SetTarget(UltimateGauge newTarget)
    {
        target = newTarget;
        Refresh();
    }

    private void Refresh()
    {
        if (target == null) return;
        slider.maxValue = target.Max;
        slider.value = target.Current;
    }

    private void Update()
    {
        if (target == null) return;
        slider.value = target.Current;
    }
}