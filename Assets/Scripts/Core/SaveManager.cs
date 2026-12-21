using System;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    private static SaveData data;

    private static string FilePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    // 初めて使うときに、自動で読み込む
    public static SaveData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    public static void Save()
    {
        if (data == null) return;

        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"セーブに失敗: {e.Message}");
        }
    }

    private static void Load()
    {
        data = new SaveData();
        if (!File.Exists(FilePath)) return;

        try
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), data);
        }
        catch (Exception e)
        {
            Debug.LogError($"ロードに失敗: {e.Message}");
            data = new SaveData();
        }
    }

    // デバッグ用: セーブを消して、最初の状態に戻す
    public static void DeleteSave()
    {
        data = new SaveData();
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }

    public static string SavePath => FilePath;

    // Unityの設定次第で、前の再生の状態が残らないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        data = null;
    }
}