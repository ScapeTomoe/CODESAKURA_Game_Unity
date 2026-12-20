using System.Collections.Generic;

// 編成画面で選んだメンバーを、戦闘シーンに渡すための置き場
public static class PartySelection
{
    private static readonly List<CharacterData> selected = new List<CharacterData>();

    public static bool HasSelection => selected.Count > 0;

    public static void Set(IEnumerable<CharacterData> members)
    {
        selected.Clear();
        selected.AddRange(members);
    }

    public static bool Contains(CharacterData data)
    {
        return selected.Contains(data);
    }
}