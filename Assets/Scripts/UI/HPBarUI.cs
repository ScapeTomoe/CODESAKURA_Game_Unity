using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class HPBarUI : MonoBehaviour
{
    [SerializeField] private HealthController target;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        Refresh();
    }

    // キャラ交代のときに、表示する相手を切り替えるために使う
    public void SetTarget(HealthController newTarget)
    {
        target = newTarget;
        Refresh();
    }

    // キャラによって最大HPが違うので、バーの長さの基準も更新する
    private void Refresh()
    {
        if (target == null) return;
        slider.maxValue = target.MaxHP;
        slider.value = target.CurrentHP;
    }

    private void Update()
    {
        if (target == null) return;
        slider.value = target.CurrentHP;
    }
}