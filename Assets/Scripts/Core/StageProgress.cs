// ステージのクリア記録
public static class StageProgress
{
    public static bool IsCleared(int stageNumber)
    {
        return SaveManager.Data.clearedStages.Contains(stageNumber);
    }

    public static void MarkCleared(int stageNumber)
    {
        if (IsCleared(stageNumber)) return;

        SaveManager.Data.clearedStages.Add(stageNumber);
        SaveManager.Save();
    }
}