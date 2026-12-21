using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ショップ画面の、商品1行ぶん
public class ShopItemRow : MonoBehaviour
{
    // この行に出す商品(Inspectorで設定する)
    [SerializeField] private ShopItem item;

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Button buyButton;

    private ShopManager manager;

    public void Init(ShopManager owner)
    {
        manager = owner;
        buyButton.onClick.AddListener(Buy);
        Refresh();
    }

    // 表示を、今のレベルと所持金に合わせて更新する
    public void Refresh()
    {
        if (item == null) return;

        int level = PlayerUpgrades.GetLevel(item.itemId);

        nameText.text = item.displayName;
        descriptionText.text = item.description;
        levelText.text = $"Lv.{level}";

        if (level >= item.maxLevel)
        {
            priceText.text = "MAX";
            buyButton.interactable = false;
            return;
        }

        int price = item.PriceAt(level);
        priceText.text = price.ToString();
        buyButton.interactable = PlayerWallet.Money >= price;
    }

    private void Buy()
    {
        int level = PlayerUpgrades.GetLevel(item.itemId);
        if (level >= item.maxLevel) return;

        // お金が足りなければ、何も起きない
        if (!PlayerWallet.TrySpend(item.PriceAt(level))) return;

        PlayerUpgrades.AddLevel(item.itemId);
        manager.OnPurchased();
    }
}