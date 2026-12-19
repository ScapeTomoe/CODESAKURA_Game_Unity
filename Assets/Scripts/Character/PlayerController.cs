using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // このキャラのデータ(Inspectorで設定する)
    [SerializeField] private CharacterData characterData;

    // 今向いている方向(上下左右のどれか)。攻撃範囲などが使う
    public Vector2 Facing { get; private set; } = Vector2.down;
    public CharacterData Data => characterData;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    // データがあればその値、なければ5を使う
    private float MoveSpeed =>
        characterData != null ? characterData.moveSpeed : 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = ReadMoveInput();

        if (moveInput != Vector2.zero)
        {
            Facing = ToFourDirections(moveInput);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * MoveSpeed;
    }

    private Vector2 ReadMoveInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return Vector2.zero;

        float x = 0f;
        float y = 0f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        if (kb.wKey.isPressed) y += 1f;
        if (kb.sKey.isPressed) y -= 1f;

        return new Vector2(x, y).normalized;
    }

    private Vector2 ToFourDirections(Vector2 v)
    {
        if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
        {
            return v.x > 0 ? Vector2.right : Vector2.left;
        }
        return v.y > 0 ? Vector2.up : Vector2.down;
    }
}