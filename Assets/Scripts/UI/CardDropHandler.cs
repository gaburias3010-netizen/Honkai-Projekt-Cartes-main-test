using UnityEngine;

public class CardDropHandler : MonoBehaviour
{
    public static CardDropHandler Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public bool TryUseCard(CardData card, DropZoneType zone)
    {
        var bm = BattleManager.Instance;
        if (bm == null) return false;

        switch (card.cardType)
        {
            case CardType.Attack:
                if (zone == DropZoneType.EnemyMain ||
                    zone == DropZoneType.EnemyReserveLeft ||
                    zone == DropZoneType.EnemyReserveRight)
                {
                    if (bm.currentState != BattleManager.GameState.PlayerTurn)
                        return false;
                    bm.PlayerPlayAttack(card);
                    return true;
                }
                return false;

            case CardType.Dodge:
                if (zone == DropZoneType.PlayerMain ||
                    zone == DropZoneType.PlayerReserveLeft ||
                    zone == DropZoneType.PlayerReserveRight)
                {
                    if (bm.currentState != BattleManager.GameState.WaitingDodge)
                        return false;
                    bm.PlayerUseDodge(card);
                    return true;
                }
                return false;

            case CardType.Spell:
                return TryUseSpell(card, zone, bm);

            case CardType.CharacterUpgrade:
                return TryUseUpgrade(card, zone, bm);
        }

        return false;
    }

    public bool TryUseCardNoTarget(CardData card)
    {
        var bm = BattleManager.Instance;
        if (bm == null) return false;

        switch (card.cardType)
        {
            case CardType.Attack:
                if (bm.currentState != BattleManager.GameState.PlayerTurn)
                    return false;
                bm.PlayerPlayAttack(card);
                return true;

            case CardType.Dodge:
                if (bm.currentState != BattleManager.GameState.WaitingDodge)
                    return false;
                bm.PlayerUseDodge(card);
                return true;

            case CardType.Spell:
                if (bm.currentState != BattleManager.GameState.PlayerTurn)
                    return false;
                switch (card.spellEffect)
                {
                    case SpellEffect.DrawCards:
                    case SpellEffect.GainSP:
                    case SpellEffect.DrainEnemySP:
                    case SpellEffect.GainSPOnSwap:
                    case SpellEffect.DealDamageAll:
                    case SpellEffect.FetchCharacter:
                    case SpellEffect.ScoutDeck:
                        bm.PlayerPlaySpell(card);
                        return true;
                }
                return false;
        }

        return false;
    }

    bool TryUseSpell(CardData card, DropZoneType zone, BattleManager bm)
    {
        if (bm.currentState != BattleManager.GameState.PlayerTurn) return false;

        switch (card.spellEffect)
        {
            // Không cần target — kéo vào sân mình hoặc ra ngoài
            case SpellEffect.DrawCards:
            case SpellEffect.GainSP:
            case SpellEffect.DrainEnemySP:
            case SpellEffect.GainSPOnSwap:
            case SpellEffect.ScoutDeck:
            case SpellEffect.FetchCharacter:
                if (zone == DropZoneType.PlayerMain ||
                    zone == DropZoneType.PlayerReserveLeft ||
                    zone == DropZoneType.PlayerReserveRight)
                {
                    bm.PlayerPlaySpell(card);
                    return true;
                }
                return false;

            // Cần chọn nhân vật cụ thể — bất kỳ ai
            case SpellEffect.DealDamageOne:
                var dmgTarget = GetCharacterFromZone(zone, bm);
                if (dmgTarget == null)
                {
                    Debug.Log("Kéo vào nhân vật cụ thể để dùng!");
                    return false;
                }
                bm.PlayerPlaySpellWithTarget(card, dmgTarget);
                return true;

            // Cần chọn nhân vật mình để tăng ATK
            case SpellEffect.BuffAttack:
                if (zone != DropZoneType.PlayerMain &&
                    zone != DropZoneType.PlayerReserveLeft &&
                    zone != DropZoneType.PlayerReserveRight)
                {
                    Debug.Log("Kéo vào nhân vật phe mình để tăng ATK!");
                    return false;
                }
                var buffTarget = GetCharacterFromZone(zone, bm);
                if (buffTarget == null) return false;
                bm.PlayerPlaySpellWithTarget(card, buffTarget);
                return true;

            // Target tất cả địch
            case SpellEffect.DealDamageAll:
                if (zone == DropZoneType.EnemyMain ||
                    zone == DropZoneType.EnemyReserveLeft ||
                    zone == DropZoneType.EnemyReserveRight)
                {
                    bm.PlayerPlaySpell(card);
                    return true;
                }
                return false;

            // Cần chọn địch cụ thể
            case SpellEffect.ForceSwap:
                if (zone == DropZoneType.EnemyMain ||
                    zone == DropZoneType.EnemyReserveLeft ||
                    zone == DropZoneType.EnemyReserveRight)
                {
                    bm.PlayerPlaySpell(card);
                    return true;
                }
                Debug.Log("Kéo vào nhân vật địch để dùng!");
                return false;

            // Cần chọn nhân vật mình để hồi HP
            case SpellEffect.HealOne:
                if (zone != DropZoneType.PlayerMain &&
                    zone != DropZoneType.PlayerReserveLeft &&
                    zone != DropZoneType.PlayerReserveRight)
                {
                    Debug.Log("Kéo vào nhân vật mình để hồi HP!");
                    return false;
                }
                var healTarget = GetCharacterFromZone(zone, bm);
                if (healTarget == null) return false;
                bm.PlayerPlaySpellWithTarget(card, healTarget);
                return true;
        }

        return false;
    }

    bool TryUseUpgrade(CardData card, DropZoneType zone, BattleManager bm)
    {
        if (bm.currentState != BattleManager.GameState.PlayerTurn) return false;
        if (card.baseCharacter == null) return false;

        var p = bm.player;

        bool isMain = p.mainCharacter?.data == card.baseCharacter &&
                       zone == DropZoneType.PlayerMain;
        bool isLeft = p.reserveLeft?.data == card.baseCharacter &&
                       zone == DropZoneType.PlayerReserveLeft;
        bool isRight = p.reserveRight?.data == card.baseCharacter &&
                       zone == DropZoneType.PlayerReserveRight;

        if (isMain || isLeft || isRight)
        {
            bm.PlayerUpgradeCharacter(card);
            return true;
        }

        Debug.Log($"Kéo vào đúng nhân vật {card.baseCharacter.cardName}!");
        return false;
    }

    CharacterInstance GetCharacterFromZone(DropZoneType zone, BattleManager bm)
    {
        switch (zone)
        {
            case DropZoneType.EnemyMain: return bm.enemy.mainCharacter;
            case DropZoneType.EnemyReserveLeft: return bm.enemy.reserveLeft;
            case DropZoneType.EnemyReserveRight: return bm.enemy.reserveRight;
            case DropZoneType.PlayerMain: return bm.player.mainCharacter;
            case DropZoneType.PlayerReserveLeft: return bm.player.reserveLeft;
            case DropZoneType.PlayerReserveRight: return bm.player.reserveRight;
            default: return null;
        }
    }
}