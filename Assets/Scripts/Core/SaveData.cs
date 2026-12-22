using System;
using System.Collections.Generic;

// セーブファイルに書き込む内容。項目はあとから増やせる
[Serializable]
public class SaveData
{
    public int money;

    // ショップで買った商品のレベル
    public List<ItemLevel> itemLevels = new List<ItemLevel>();
    // クリア済みのステージ番号(1, 2, 3...)
    public List<int> clearedStages = new List<int>();
}

[Serializable]
public class ItemLevel
{
    public string itemId;
    public int level;
}