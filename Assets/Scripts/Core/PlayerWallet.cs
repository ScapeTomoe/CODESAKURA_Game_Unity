using UnityEngine;

// 所持金。シーンをまたいでも残る
public static class PlayerWallet
{
    public static int Money { get; private set; }

    public static void Add(int amount)
    {
        if (amount > 0)
        {
            Money += amount;
        }
    }

    // Unityの設定次第で、前の再生の状態が残らないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Money = 0;
    }
}