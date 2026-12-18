using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class HPBarUI : MonoBehaviour
{
    // HPを表示する相手(Inspectorで設定する)
    [SerializeField] private HealthController target;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        if (target != null)
        {
            slider.maxValue = target.MaxHP;
            slider.value = target.CurrentHP;
        }
    }

    private void Update()
    {
        if (target == null) return;
        slider.value = target.CurrentHP;
    }
}