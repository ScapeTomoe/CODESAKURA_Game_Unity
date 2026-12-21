using UnityEngine;

public class StageLoader : MonoBehaviour
{
    [SerializeField] private GameObject[] stages; // ステージ1、2、3の順

    private void Awake()
    {
        for (int i = 0; i < stages.Length; i++)
        {
            stages[i].SetActive(i == StageSelection.StageNumber - 1);
        }
    }
}