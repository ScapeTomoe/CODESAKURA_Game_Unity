#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// テスト用: メニューの Tools から、セーブを操作する
public static class SaveTools
{
    [MenuItem("Tools/セーブデータを消す")]
    private static void Delete()
    {
        SaveManager.DeleteSave();
        Debug.Log("セーブデータを消しました");
    }

    [MenuItem("Tools/所持金を +1000")]
    private static void AddMoney()
    {
        PlayerWallet.Add(1000);
        Debug.Log($"所持金: {PlayerWallet.Money}");
    }

    [MenuItem("Tools/セーブの保存先を表示")]
    private static void ShowPath()
    {
        Debug.Log(SaveManager.SavePath);
    }
}
#endif