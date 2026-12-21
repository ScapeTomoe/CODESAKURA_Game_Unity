using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ショップ画面の管理
public class ShopManager : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private Button backButton;

    // 商品の行(上から順に入れる)
    [SerializeField] private ShopItemRow[] rows;

    // 買ったときの音(なくてもよい)
    [SerializeField] private AudioClip buySound;

    // 「戻る」で開く、編成画面のシーン名
    [SerializeField] private string formationSceneName = "FormationScene";

    private void Start()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(BackToFormation);
        }

        foreach (var row in rows)
        {
            row.Init(this);
        }
        RefreshMoney();
    }

    // 買ったあとに、行から呼ばれる
    public void OnPurchased()
    {
        Sfx.Play(buySound);
        RefreshMoney();

        // 所持金が減ったので、全部の行の「買えるか」を更新する
        foreach (var row in rows)
        {
            row.Refresh();
        }
    }

    public void RefreshMoney()
    {
        if (moneyText != null)
        {
            moneyText.text = $"所持金  {PlayerWallet.Money}";
        }
    }

    private void BackToFormation()
    {
        SceneManager.LoadScene(formationSceneName);
    }
}