public class CardInstance
{
    public CardData data;
    public int currentHP;
    public bool isDead => currentHP <= 0;

    public CardInstance(CardData data)
    {
        this.data = data;
        this.currentHP = data.maxHP;
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;
        if (currentHP < 0) currentHP = 0;
    }
}