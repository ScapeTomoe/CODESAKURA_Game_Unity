using UnityEngine;

// ショップで買った強化のレベルを、セーブデータに出し入れする
public static class PlayerUpgrades
{
    // 商品のデータ一覧(Resources/ShopItems の中のアセットを読む)
    private static ShopItem[] catalog;

    private static ShopItem[] Catalog
    {
        get
        {
            if (catalog == null)
            {
                catalog = Resources.LoadAll<ShopItem>("ShopItems");
            }
            return catalog;
        }
    }

    public static int GetLevel(string itemId)
    {
        foreach (var entry in SaveManager.Data.itemLevels)
        {
            if (entry.itemId == itemId) return entry.level;
        }
        return 0;
    }

    public static void AddLevel(string itemId)
    {
        foreach (var entry in SaveManager.Data.itemLevels)
        {
            if (entry.itemId == itemId)
            {
                entry.level++;
                SaveManager.Save();
                return;
            }
        }

        SaveManager.Data.itemLevels.Add(
            new ItemLevel { itemId = itemId, level = 1 });
        SaveManager.Save();
    }

    // 買った強化で、足される量の合計(効果の種類ごと)
    public static int GetBonus(ShopEffect effect)
    {
        int total = 0;
        foreach (var item in Catalog)
        {
            if (item.effect != effect) continue;
            total += GetLevel(item.itemId) * item.effectPerLevel;
        }
        return total;
    }

    // Unityの設定次第で、前の再生の状態が残らないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        catalog = null;
    }
}