using UnityEngine;
using UnityEngine.InputSystem;

public class PartyManager : MonoBehaviour
{
    [SerializeField] private GameObject[] members;
    [SerializeField] private CameraController cameraController;

    [Header("画面のバー")]
    [SerializeField] private HPBarUI hpBar;
    [SerializeField] private UltimateBarUI ultimateBar;

    private static readonly Key[] SwitchKeys =
        { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

    private int currentIndex;

    // 戦闘が終わったあと、操作を受け付けなくする
    private bool locked;

    // 今操作しているキャラ
    public GameObject CurrentMember => members[currentIndex];

    // 全員が戦闘不能か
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

        // 操作中のキャラが倒れたら、生きている仲間に自動で交代する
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
            // 倒れているキャラには交代できない
            if (i != currentIndex
                && !IsDead(members[i])
                && kb[SwitchKeys[i]].wasPressedThisFrame)
            {
                SwitchTo(i);
                break;
            }
        }
    }

    // 全員の操作を止める(負けたときに呼ぶ)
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

    // 今のキャラの次から順に、生きているキャラを探す(いなければ -1)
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

        Debug.Log($"{members[currentIndex].name} に交代");
    }

    private void SetControlled(GameObject member, bool controlled)
    {
        member.GetComponent<PlayerController>().enabled = controlled;
        member.GetComponent<AttackController>().enabled = controlled;
        member.GetComponent<UltimateAttack>().enabled = controlled;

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
    }
}