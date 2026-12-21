using UnityEngine;

public enum ShopEffect
{
    AttackUp,   // 全員の攻撃力
    MaxHpUp     // 全員の最大HP
}

[CreateAssetMenu(menuName = "CODESAKURA/ShopItem", fileName = "ShopItem")]
public class ShopItem : ScriptableObject
{
    // セーブデータで使う名前。一度決めたら、変えない
    public string itemId;

    public string displayName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("効果")]
    public ShopEffect effect;
    // 1レベルあがるごとに、増える量
    public int effectPerLevel = 1;
    public int maxLevel = 10;

    [Header("値段")]
    public int basePrice = 100;
    // レベルが1上がるごとに、増える値段
    public int priceIncrease = 50;

    // 今のレベルのときに、次の1レベルを買う値段
    public int PriceAt(int currentLevel)
    {
        return basePrice + priceIncrease * currentLevel;
    }
}