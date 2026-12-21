// 所持金。セーブデータに保存されるので、ゲームを閉じても残る
public static class PlayerWallet
{
    public static int Money => SaveManager.Data.money;

    public static void Add(int amount)
    {
        if (amount <= 0) return;

        SaveManager.Data.money += amount;
        SaveManager.Save();
    }

    // お金が足りていれば、引いてtrueを返す。足りなければ何もせずfalse
    public static bool TrySpend(int amount)
    {
        if (amount < 0 || SaveManager.Data.money < amount) return false;

        SaveManager.Data.money -= amount;
        SaveManager.Save();
        return true;
    }
}