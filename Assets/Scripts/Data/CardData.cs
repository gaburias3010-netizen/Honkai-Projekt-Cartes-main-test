using UnityEngine;

public enum QTECondition
{
    AllyAttacked,
    AllyUsedSkill,
    EnemyAttacked,
    AllyHPBelow50,
}

public enum QTEEffect
{
    None,
    GainSP,
    DealDamage,
    DealDamageAll,
    HealAlly,
    DrawCard,
    BuffAttack,
}

public enum UltimateEffect
{
    DealDamage,
    DealDamageScaled,
    DealDamageAll,
    DealDamageDiscard,
    DealDamageDiscardAll,
    HealSelf,
    HealAll,
    DrawCards,
    GainSP,
    DrainEnemySP,
    BuffAttack,
    BuffAttackAll,
    DebuffEnemyAttack,
    ForceSwap,
}

public enum CardType
{
    Attack,
    Dodge,
    Spell,
    Character,
    CharacterUpgrade
}

public enum SpellEffect
{
    None,
    DrawCards,           // Rút thêm bài
    DealDamageOne,       // Gây damage 1 mục tiêu chỉ định
    DealDamageAll,       // Gây damage tất cả địch
    HealOne,             // Hồi HP 1 nhân vật chỉ định
    HealAll,             // Hồi HP tất cả đồng đội
    GainSP,              // Hồi SP cho mình
    DrainEnemySP,        // Trừ SP địch
    BuffAttack,          // Tăng ATK 1 nhân vật chỉ định (1 lượt)
    BuffAttackAll,       // Tăng ATK tất cả đồng đội (1 lượt)
    DebuffEnemyAttack,   // Giảm ATK địch chính
    ForceSwap,           // Cưỡng chế đổi chỗ địch
    GainSPOnSwap,        // Hồi SP khi đổi chỗ
    FetchCharacter,      // Rút thẻ nhân vật tiến cấp từ deck
    DealDamageDiscard,   // Gây damage + bỏ bài tăng damage
    DrainEnemyCard,      // Làm địch bỏ bài
    GainSPPerDiscard,    // Hồi SP theo số bài bỏ
    ScoutDeck,           // Xem 4 lá trên deck
}

[CreateAssetMenu(fileName = "NewCard", menuName = "CardGame/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Thông tin cơ bản")]
    public string cardName;
    public Sprite artwork;
    [TextArea] public string description;

    [Header("Loại lá bài")]
    public CardType cardType;

    [Header("Chỉ số nhân vật (Character và CharacterUpgrade)")]
    public int maxHP;
    public int attack;

    [Header("Tiến cấp (chỉ dùng cho CharacterUpgrade)")]
    public int upgradeSPCost;
    public CardData baseCharacter;

    [Header("Skill Tất Sát (Character và CharacterUpgrade)")]
    public bool hasUltimate;
    public int ultimateSPCost;
    public UltimateEffect ultimateEffect;
    public int ultimateDamage;
    public int ultimateValue;
    [TextArea] public string ultimateDescription;

    [Header("QTE (Character và CharacterUpgrade)")]
    public bool hasQTE;
    public QTECondition qteCondition;
    public QTEEffect qteEffect;
    public int qteValue;
    public bool qteLimitOnce;
    [TextArea] public string qteDescription;

    [Header("Thẻ Phép (Spell)")]
    public SpellEffect spellEffect;
    public int spellValue;
}