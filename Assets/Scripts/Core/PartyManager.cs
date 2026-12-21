using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PartyManager : MonoBehaviour
{
    [SerializeField] private GameObject[] members;
    [SerializeField] private CameraController cameraController;
    [Header("効果音")]
[SerializeField] private AudioClip switchSound;
    [Header("画面のバー")]
    [SerializeField] private HPBarUI hpBar;
    [SerializeField] private UltimateBarUI ultimateBar;
    [SerializeField] private SkillIconUI skillIcons;
    private static readonly Key[] SwitchKeys =
        { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

    private int currentIndex;
    private bool locked;

    public GameObject CurrentMember => members[currentIndex];
    // 今操作しているキャラ
    
    // パーティー全員(敵が狙う相手を探すときに使う)
    public GameObject[] Members => members;
    public bool AllDead
    {
        get
        {
            foreach (var m in members)
            {
                if (!IsDead(m)) return false;
            }
            return true;
        }
    }

    private void Awake()
{
    // Inspectorには5人全員を入れておき、ここで戦う4人に絞る
    members = BuildParty();
}

private GameObject[] BuildParty()
{
    var result = new List<GameObject>();

    foreach (var candidate in members)
    {
        bool chosen;
        if (PartySelection.HasSelection)
        {
            // 編成画面で選ばれたキャラか
            var data = candidate.GetComponent<PlayerController>().Data;
            chosen = PartySelection.Contains(data);
        }
        else
        {
            // 編成を通っていないとき(BattleSceneを直接Playしたとき)は左から4人
            chosen = result.Count < 4;
        }

        if (chosen)
        {
            result.Add(candidate);
        }
        else
        {
            candidate.SetActive(false);
        }
    }

    return result.ToArray();
}

    private void Start()
    {
        for (int i = 0; i < members.Length; i++)
        {
            members[i].SetActive(true);
            SetControlled(members[i], i == currentIndex);
        }
        Focus();
    }

    private void Update()
    {
        if (locked) return;

        if (IsDead(CurrentMember))
        {
            int next = FindAliveIndex();
            if (next >= 0)
            {
                SwitchTo(next);
            }
            return;
        }

        var kb = Keyboard.current;
        if (kb == null) return;

        for (int i = 0; i < members.Length && i < SwitchKeys.Length; i++)
        {
            if (i != currentIndex
                && !IsDead(members[i])
                && kb[SwitchKeys[i]].wasPressedThisFrame)
            {
                SwitchTo(i);
                break;
            }
        }
    }

    // 全員の操作とAIを止める(負けたときに呼ぶ)
    public void LockControl()
    {
        locked = true;
        foreach (var m in members)
        {
            SetControlled(m, false);
        }
    }

    private bool IsDead(GameObject member)
    {
        return member.GetComponent<HealthController>().IsDead;
    }

    private int FindAliveIndex()
    {
        for (int step = 1; step < members.Length; step++)
        {
            int i = (currentIndex + step) % members.Length;
            if (!IsDead(members[i])) return i;
        }
        return -1;
    }

    private void SwitchTo(int index)
    {
        SetControlled(members[currentIndex], false);
        currentIndex = index;
        SetControlled(members[currentIndex], true);
        Focus();
        Sfx.Play(switchSound);

        Debug.Log($"{members[currentIndex].name} に交代");
    }

    // controlled=true なら人間が操作、false ならAIが動く(ロック中はどちらも止まる)
    private void SetControlled(GameObject member, bool controlled)
    {
        member.GetComponent<PlayerController>().enabled = controlled;
        member.GetComponent<AttackController>().enabled = controlled;
        member.GetComponent<UltimateAttack>().enabled = controlled;

        var ai = member.GetComponent<AllyAI>();
        if (ai != null)
        {
            ai.enabled = !controlled && !locked;
        }

        if (!controlled)
        {
            member.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    private void Focus()
    {
        GameObject current = members[currentIndex];

        if (cameraController != null)
        {
            cameraController.SetTarget(current.transform);
        }
        if (hpBar != null)
        {
            hpBar.SetTarget(current.GetComponent<HealthController>());
        }
        if (ultimateBar != null)
        {
            ultimateBar.SetTarget(current.GetComponent<UltimateGauge>());
        }
        if (skillIcons != null)
{
    skillIcons.SetTarget(
        current.GetComponent<PlayerController>().Data,
        current.GetComponent<AttackController>(),
        current.GetComponent<UltimateGauge>());
}
    }
}