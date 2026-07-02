public enum SlotPosition { Main, ReserveLeft, ReserveRight }

public class CharacterInstance
{
    public CardData data;
    public int currentHP;
    public int attackBuff;        // buff vĩnh viễn trong trận
    public int tempAttackBuff;    // buff tạm 1 lượt
    public bool hasGainSPOnSwap;
    public SlotPosition position;

    // QTE
    public bool isQTEReady;
    public bool hasUsedQTEThisTurn;
    public bool hasDrawnCardByQTEThisTurn;

    public bool isDead => currentHP <= 0;
    public int CurrentAttack => data.attack + attackBuff + tempAttackBuff;

    public CharacterInstance(CardData data, SlotPosition position)
    {
        this.data = data;
        this.currentHP = data.maxHP;
        this.position = position;
        this.attackBuff = 0;
        this.tempAttackBuff = 0;
        this.isQTEReady = false;
        this.hasUsedQTEThisTurn = false;
        this.hasDrawnCardByQTEThisTurn = false;
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;
        if (currentHP < 0) currentHP = 0;
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > data.maxHP) currentHP = data.maxHP;
    }

    public void RestoreFullHP()
    {
        currentHP = data.maxHP;
    }

    public void ResetTempBuffs()
    {
        // KHÔNG reset attackBuff — đó là buff vĩnh viễn trong trận
        tempAttackBuff = 0; // chỉ reset buff tạm 1 lượt
        hasGainSPOnSwap = false;
        isQTEReady = false;
        hasUsedQTEThisTurn = false;
        hasDrawnCardByQTEThisTurn = false;
    }

    public bool CheckQTECondition(QTECondition trigger)
    {
        if (!data.hasQTE) return false;
        if (position == SlotPosition.Main) return false;
        if (data.qteLimitOnce && hasUsedQTEThisTurn) return false;
        return data.qteCondition == trigger;
    }

    public void SetQTEReady(bool ready)
    {
        if (!data.hasQTE) return;
        if (position == SlotPosition.Main) return;
        isQTEReady = ready;
    }
}