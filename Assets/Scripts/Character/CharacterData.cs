using UnityEngine;

[CreateAssetMenu(
    fileName = "CharacterData",
    menuName = "CODESAKURA/Character Data"
)]
public class CharacterData : ScriptableObject
{
    public string characterId;
    public string characterName;

    public int maxHP;
    public int attack;
    public int defense;

    public float moveSpeed;
    public float attackSpeed;

    [Header("技アイコン")]
public Sprite strongAttackIcon;
public Sprite ultimateIcon;

    public Sprite portrait;
    public RuntimeAnimatorController animator;

    // 通常攻撃・強化攻撃のときに鳴る音
public AudioClip attackSound;

// ショップで買った強化を足した、実際の値
public int EffectiveAttack => attack + PlayerUpgrades.GetBonus(ShopEffect.AttackUp);
public int EffectiveMaxHP => maxHP + PlayerUpgrades.GetBonus(ShopEffect.MaxHpUp);
}