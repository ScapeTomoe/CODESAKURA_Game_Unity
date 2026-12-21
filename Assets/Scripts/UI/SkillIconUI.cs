using UnityEngine;
using UnityEngine.UI;

// 今操作しているキャラの、強化攻撃と必殺技のアイコンを表示する
public class SkillIconUI : MonoBehaviour
{
    [Header("強化攻撃(Kキー)")]
    [SerializeField] private Image strongIcon;
    // 使えるまでの時間を見せる、暗いカバー(strongIconの子)
    [SerializeField] private Image strongCooldown;

    [Header("必殺技(Rキー)")]
    // 暗くしたアイコン(ゲージが空のときの見た目)
    [SerializeField] private Image ultimateBase;
    // ゲージの分だけ色がつく部分(ultimateBaseの子)
    [SerializeField] private Image ultimateFill;

    [Header("満タンのときの脈打ち")]
    [SerializeField] private float pulseSpeed = 6f;
    [SerializeField] private float pulseSize = 0.08f;

    private AttackController attack;
    private UltimateGauge gauge;

    // キャラ交代のときに、表示する相手を切り替えるために使う
    public void SetTarget(
        CharacterData data, AttackController newAttack, UltimateGauge newGauge)
    {
        attack = newAttack;
        gauge = newGauge;

        if (data == null) return;

        SetSprite(strongIcon, data.strongAttackIcon);
        SetSprite(strongCooldown, data.strongAttackIcon);
        SetSprite(ultimateBase, data.ultimateIcon);
        SetSprite(ultimateFill, data.ultimateIcon);
    }

    private static void SetSprite(Image image, Sprite sprite)
    {
        if (image != null)
        {
            image.sprite = sprite;
        }
    }

    private void Update()
    {
        if (attack != null && strongCooldown != null)
        {
            strongCooldown.fillAmount = attack.CooldownRatio;
        }

        if (gauge != null && ultimateFill != null)
        {
            float ratio = gauge.Max > 0f ? gauge.Current / gauge.Max : 0f;
            ultimateFill.fillAmount = ratio;

            // 満タンのときは、アイコンを少し脈打たせて、撃てると知らせる
            float scale = 1f;
            if (gauge.IsFull)
            {
                scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseSize;
            }
            ultimateBase.transform.localScale = Vector3.one * scale;
        }
    }
}