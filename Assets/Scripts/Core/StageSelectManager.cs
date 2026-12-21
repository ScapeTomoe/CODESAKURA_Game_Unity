using UnityEngine;
using UnityEngine.SceneManagement;

// 選んだステージ番号を、シーンをまたいで覚えておく
public static class StageSelection
{
    public static int StageNumber = 1;
}

public class StageSelectManager : MonoBehaviour
{
    public void SelectStage(int stageNumber)
    {
        StageSelection.StageNumber = stageNumber;
        SceneManager.LoadScene("FormationScene");
    }
}