using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerState
{
    public string playerName;

    public CharacterInstance mainCharacter;
    public CharacterInstance reserveLeft;
    public CharacterInstance reserveRight;

    public int currentSP;
    public int score;
    public const int MaxSP = 15;
    public const int WinScore = 4;

    public bool hasSwappedThisTurn;

    public PlayerState(string name)
    {
        playerName = name;
        currentSP = 0;
        score = 0;
        hasSwappedThisTurn = false;
    }

    public void SetupCharacters(CardData main, CardData left, CardData right)
    {
        mainCharacter = new CharacterInstance(main, SlotPosition.Main);
        reserveLeft = new CharacterInstance(left, SlotPosition.ReserveLeft);
        reserveRight = new CharacterInstance(right, SlotPosition.ReserveRight);
    }

    public void GainSP(int amount = 1)
    {
        currentSP += amount;
        if (currentSP > MaxSP) currentSP = MaxSP;
    }

    public bool SpendSP(int amount)
    {
        if (currentSP <= 0) return false;

        // Trừ hết SP còn lại nếu không đủ
        currentSP -= amount;
        if (currentSP < 0) currentSP = 0;
        return true;
    }

    public void AddScore()
    {
        score++;
    }

    public bool HasWon => score >= WinScore;

    public bool SwapMainWith(bool isLeft, bool isQTE = false)
    {
        // Chỉ check giới hạn nếu không phải QTE
        if (!isQTE && hasSwappedThisTurn)
        {
            Debug.Log("Đã đổi vị trí lượt này rồi!");
            return false;
        }

        CharacterInstance reserve = isLeft ? reserveLeft : reserveRight;
        if (reserve == null) return false;

        var temp = mainCharacter;
        mainCharacter = reserve;

        if (isLeft) reserveLeft = temp;
        else reserveRight = temp;

        mainCharacter.position = SlotPosition.Main;
        temp.position = isLeft ? SlotPosition.ReserveLeft
                                        : SlotPosition.ReserveRight;

        // Chỉ đánh dấu đã swap nếu không phải QTE
        if (!isQTE)
            hasSwappedThisTurn = true;

        if (mainCharacter.hasGainSPOnSwap) GainSP(1);

        Debug.Log($"Đã đổi {temp.data.cardName} → {mainCharacter.data.cardName} lên chính");
        return true;
    }

    public void AutoSwapOnDeath()
    {
        var reserves = new List<CharacterInstance>();
        if (reserveLeft != null && !reserveLeft.isDead) reserves.Add(reserveLeft);
        if (reserveRight != null && !reserveRight.isDead) reserves.Add(reserveRight);

        if (reserves.Count == 0)
        {
            mainCharacter = null;
            return;
        }

        var next = reserves.OrderByDescending(c => c.currentHP).First();

        mainCharacter.RestoreFullHP();
        mainCharacter.ResetTempBuffs();

        if (next == reserveLeft)
        {
            reserveLeft = mainCharacter;
            reserveLeft.position = SlotPosition.ReserveLeft;
        }
        else
        {
            reserveRight = mainCharacter;
            reserveRight.position = SlotPosition.ReserveRight;
        }

        mainCharacter = next;
        mainCharacter.position = SlotPosition.Main;

        Debug.Log($"{next.data.cardName} tự động lên chính!");
    }

    public void OnTurnStart()
    {
        hasSwappedThisTurn = false;

        mainCharacter?.ResetTempBuffs();
        reserveLeft?.ResetTempBuffs();
        reserveRight?.ResetTempBuffs();
    }

    public List<CharacterInstance> GetAllAlive()
    {
        var list = new List<CharacterInstance>();
        if (mainCharacter != null && !mainCharacter.isDead) list.Add(mainCharacter);
        if (reserveLeft != null && !reserveLeft.isDead) list.Add(reserveLeft);
        if (reserveRight != null && !reserveRight.isDead) list.Add(reserveRight);
        return list;
    }

    public bool IsDefeated => mainCharacter == null ||
                              (mainCharacter.isDead &&
                               GetAllAlive().Count == 0);
}