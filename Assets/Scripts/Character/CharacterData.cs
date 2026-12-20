using UnityEngine;

[CreateAssetMenu(
    fileName = "CharacterData",
    menuName = "CODE SAKURA/Character Data"
)]
public class CharacterData : ScriptableObject
{
    public string characterId;
    public string characterName;

    public int maxHP;
    public int attack;
    public int defense;

    public float moveSpeed;
    public float attackSpeed;

    public Sprite portrait;
    public RuntimeAnimatorController animator;

    // 通常攻撃・強化攻撃のときに鳴る音
public AudioClip attackSound;
}