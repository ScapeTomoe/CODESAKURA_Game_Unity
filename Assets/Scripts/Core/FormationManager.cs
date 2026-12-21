using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class FormationManager : MonoBehaviour
{
    // 左から順に、5人分のスロットを入れる
    [SerializeField] private FormationSlot[] slots;
    [SerializeField] private int maxMembers = 4;

    // 出撃ボタン
    [SerializeField] private Button startButton;
    // ショップ画面に行くボタン
[SerializeField] private Button shopButton;
[SerializeField] private string shopSceneName = "ShopScene";
    // 出撃したときに開く、戦闘シーンの名前
    [SerializeField] private string battleSceneName = "TestScene";

    [Header("効果音")]
    [SerializeField] private AudioClip selectSound;
    [SerializeField] private AudioClip deselectSound;
    [SerializeField] private AudioClip startSound;
    // スタート音を鳴らしてから、戦闘シーンに移動するまでの待ち時間(秒)
    [SerializeField] private float startDelay = 1.5f;

    private readonly List<FormationSlot> selected = new List<FormationSlot>();
    private AudioSource audioSource;
    private bool isStarting;

    public int SelectedCount => selected.Count;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Init(this);

            // 最初は、左から4人を選んだ状態にする
            bool select = i < maxMembers;
            if (select)
            {
                selected.Add(slots[i]);
            }
            slots[i].SetSelected(select);
        }

        if (startButton != null)
        {
            startButton.onClick.AddListener(StartBattle);
        }
        if (shopButton != null)
{
    shopButton.onClick.AddListener(OpenShop);
}
        UpdateStartButton();
    }

    public void OnSlotClicked(FormationSlot slot)
    {
        // 出撃の待ち時間中は、編成を変えられない
        if (isStarting) return;

        if (selected.Contains(slot))
        {
            selected.Remove(slot);
            slot.SetSelected(false);
            PlaySound(deselectSound);
        }
        else if (selected.Count < maxMembers)
        {
            selected.Add(slot);
            slot.SetSelected(true);
            PlaySound(selectSound);
        }
        else
        {
            Debug.Log($"{maxMembers}人までしか選べません");
            return;
        }

        Debug.Log($"選択中: {selected.Count}/{maxMembers}");
        UpdateStartButton();
    }

    // ちょうど4人選ばれているときだけ、押せるようにする
    private void UpdateStartButton()
    {
        if (startButton != null)
        {
            startButton.interactable = selected.Count == maxMembers;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void StartBattle()
    {
        if (isStarting || selected.Count != maxMembers) return;
        isStarting = true;

        // 待っている間にボタンを連打されないようにする
        if (startButton != null)
        {
            startButton.interactable = false;
        }

        // 左から順に、選ばれたキャラのデータを集める
        var members = new List<CharacterData>();
        foreach (var slot in slots)
        {
            if (slot.IsSelected)
            {
                members.Add(slot.Data);
            }
        }
        PartySelection.Set(members);

        PlaySound(startSound);
        StartCoroutine(LoadBattleAfterDelay());
    }

    private IEnumerator LoadBattleAfterDelay()
    {
        // スタート音が最後まで鳴るのを待ってから、シーンを移動する
        yield return new WaitForSeconds(startDelay);
        SceneManager.LoadScene(battleSceneName);
    }

    private void OpenShop()
{
    // 出撃の待ち時間中は、移動しない
    if (isStarting) return;

    SceneManager.LoadScene(shopSceneName);
}
}