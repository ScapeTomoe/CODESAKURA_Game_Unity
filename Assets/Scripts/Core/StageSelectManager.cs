using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 選んだステージ番号を、シーンをまたいで覚えておく
public static class StageSelection
{
    public static int StageNumber = 1;
}

public class StageSelectManager : MonoBehaviour
{
    // ステージ1, 2, 3の順に入れる
    [SerializeField] private Button[] stageButtons;
    [SerializeField] private TMP_Text[] stageLabels;

    [Header("デバッグ用")]
    // オンにすると、全ステージを選べる(動作確認用)
    [SerializeField] private bool unlockAll = false;

    private void Start()
    {
        for (int i = 0; i < stageButtons.Length; i++)
        {
            int stageNumber = i + 1;
            bool unlocked = IsUnlocked(stageNumber);

            stageButtons[i].interactable = unlocked;

            string text = $"ステージ{stageNumber}";
            if (!unlocked)
            {
                text += "\nLOCK";
            }
            else if (StageProgress.IsCleared(stageNumber))
            {
                text += "\nCLEAR";
            }
            stageLabels[i].text = text;
        }
    }

    // ステージ1は最初から。それ以外は、1つ前をクリアしたら
    private bool IsUnlocked(int stageNumber)
    {
        if (unlockAll) return true;
        if (stageNumber <= 1) return true;
        return StageProgress.IsCleared(stageNumber - 1);
    }

    public void SelectStage(int stageNumber)
    {
        if (!IsUnlocked(stageNumber)) return;

        StageSelection.StageNumber = stageNumber;
        SceneManager.LoadScene("FormationScene");
    }
}