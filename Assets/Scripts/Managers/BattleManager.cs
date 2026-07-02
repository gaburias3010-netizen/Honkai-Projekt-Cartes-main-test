using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("Setup nhân vật")]
    public CardData playerMain;
    public CardData playerReserveLeft;
    public CardData playerReserveRight;
    public CardData enemyMain;
    public CardData enemyReserveLeft;
    public CardData enemyReserveRight;

    [Header("Deck Manager")]
    public DeckManager playerDeck;
    public DeckManager enemyDeck;

    public enum GameState
    {
        PlayerTurn,
        WaitingDodge,
        EnemyTurn,
        GameOver
    }
    public GameState currentState;

    public PlayerState player;
    public PlayerState enemy;

    private int _pendingDamage;
    private bool _isPlayerAttacking;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InitGame();
    }

    // ==================== INIT ====================

    void InitGame()
    {
        player = new PlayerState("Player");
        enemy = new PlayerState("Enemy");

        player.SetupCharacters(playerMain, playerReserveLeft, playerReserveRight);
        enemy.SetupCharacters(enemyMain, enemyReserveLeft, enemyReserveRight);

        var playerOpening = playerDeck.DrawOpeningHand();
        var enemyOpening = enemyDeck.DrawOpeningHand();

        Debug.Log($"Player rút 5 lá đầu trận: " +
                  string.Join(", ", playerOpening.Select(c => c.cardName)));
        Debug.Log($"Enemy rút 5 lá đầu trận: " +
                  string.Join(", ", enemyOpening.Select(c => c.cardName)));

        foreach (var card in playerOpening)
            HandUIManager.Instance?.AddCardToHand(card);

        EnemyHandUI.Instance?.RefreshHand(enemyDeck.HandCount);

        BattleFieldUI.Instance?.RefreshAll();
        GameUIManager.Instance?.RefreshAll();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.Refresh();

        StartPlayerTurn();
    }

    // ==================== PLAYER TURN ====================

    void StartPlayerTurn()
    {
        currentState = GameState.PlayerTurn;
        player.OnTurnStart();
        BattleFieldUI.Instance?.RefreshAll();

        ResetAllQTE(player);
        ResetAllQTE(enemy);
        BattleFieldUI.Instance?.RefreshQTEButtons();
        BattleFieldUI.Instance?.RefreshUltimateButtons();

        var drawn = playerDeck.DrawForTurnStart();
        Debug.Log($"Rút {drawn.Count} lá: " +
                  string.Join(", ", drawn.Select(c => c.cardName)));

        foreach (var card in drawn)
            HandUIManager.Instance?.AddCardToHand(card);

        GameUIManager.Instance?.RefreshAll();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.Refresh();
        HandUIManager.Instance?.RefreshAllHighlights();
    }

    public void PlayerPlayAttack(CardData card)
    {
        if (currentState != GameState.PlayerTurn) return;
        if (card.cardType != CardType.Attack) return;

        playerDeck.PlayCard(card);
        player.GainSP();

        _pendingDamage = player.mainCharacter.CurrentAttack;
        _isPlayerAttacking = true;

        Debug.Log($"Player tấn công — ATK: {_pendingDamage} " +
                  $"SP: {player.currentSP}/{PlayerState.MaxSP}");

        GameUIManager.Instance?.RefreshSP();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.RefreshPlayer();

        CheckAndTriggerQTE(player, QTECondition.AllyAttacked);
        AskForDodge(isPlayerAttacking: true);
    }

    public void PlayerPlaySpell(CardData card)
    {
        if (currentState != GameState.PlayerTurn) return;
        if (card.cardType != CardType.Spell) return;

        playerDeck.PlayCard(card);
        ResolveSpell(card, player, enemy);

        GameUIManager.Instance?.RefreshAll();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.RefreshPlayer();
    }

    public void PlayerPlaySpellWithTarget(CardData card, CharacterInstance specificTarget)
    {
        if (currentState != GameState.PlayerTurn) return;
        if (card.cardType != CardType.Spell) return;

        playerDeck.PlayCard(card);
        ResolveSpellWithTarget(card, player, enemy, specificTarget);

        GameUIManager.Instance?.RefreshAll();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.RefreshPlayer();
    }

    void ResolveSpellWithTarget(CardData card, PlayerState caster,
                                 PlayerState enemyState,
                                 CharacterInstance specificTarget)
    {
        switch (card.spellEffect)
        {
            case SpellEffect.DealDamageOne:
                if (specificTarget == null) return;
                specificTarget.TakeDamage(card.spellValue);
                Debug.Log($"Gây {card.spellValue} damage lên " +
                          $"{specificTarget.data.cardName}!");
                BattleFieldUI.Instance?.RefreshAll();

                bool targetIsEnemy = IsEnemyCharacter(specificTarget);
                var loser = targetIsEnemy ? enemyState : caster;
                var scorer = targetIsEnemy ? caster : enemyState;

                if (specificTarget.isDead)
                    HandleCharacterDeath(loser, scorer);
                break;

            case SpellEffect.HealOne:
                if (specificTarget == null) return;
                specificTarget.Heal(card.spellValue);
                Debug.Log($"Hồi {card.spellValue} HP cho " +
                          $"{specificTarget.data.cardName}!");
                BattleFieldUI.Instance?.RefreshAll();
                break;

            case SpellEffect.BuffAttack:
                if (specificTarget == null) return;
                specificTarget.tempAttackBuff += card.spellValue;
                Debug.Log($"Tăng ATK +{card.spellValue} cho " +
                          $"{specificTarget.data.cardName} trong lượt này! " +
                          $"ATK hiện tại: {specificTarget.CurrentAttack}");
                BattleFieldUI.Instance?.RefreshAll();
                break;

            case SpellEffect.FetchCharacter:
                var upgradeCards = playerDeck.GetAllCharacterUpgradeCards();
                if (upgradeCards.Count == 0)
                {
                    Debug.Log("Không có thẻ nhân vật tiến cấp trong bộ bài!");
                    return;
                }
                DiscardSelectUI.Instance?.Show(
                    upgradeCards,
                    "Chọn 1 thẻ nhân vật tiến cấp để rút lên tay",
                    minDiscard: 1,
                    maxDiscard: 1,
                    onConfirm: (selected) =>
                    {
                        foreach (var c in selected)
                        {
                            playerDeck.FetchCardToHand(c);
                            HandUIManager.Instance?.AddCardToHand(c);
                        }
                        HandUIManager.Instance?.RefreshAllHighlights();
                        DeckAreaUI.Instance?.Refresh();
                        Debug.Log($"Tiếp Tế: Rút {selected[0].cardName} lên tay!");
                    }
                );
                break;

            default:
                ResolveSpell(card, caster, enemyState);
                break;
        }
    }

    bool IsEnemyCharacter(CharacterInstance character)
    {
        return enemy.mainCharacter == character ||
               enemy.reserveLeft == character ||
               enemy.reserveRight == character;
    }

    public void PlayerSwap(bool isLeft)
    {
        if (currentState != GameState.PlayerTurn) return;
        player.SwapMainWith(isLeft, isQTE: false);
        BattleFieldUI.Instance?.RefreshPlayer();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        GameUIManager.Instance?.RefreshSP();
    }

    public void PlayerUseUltimate()
    {
        if (currentState != GameState.PlayerTurn) return;

        var character = player.mainCharacter;
        if (!character.data.hasUltimate)
        {
            Debug.Log("Nhân vật này không có Skill Tất Sát!");
            return;
        }
        if (player.currentSP < character.data.ultimateSPCost)
        {
            Debug.Log("Không đủ SP!");
            return;
        }

        player.SpendSP(character.data.ultimateSPCost);

        Debug.Log($"Player dùng Skill Tất Sát: {character.data.cardName}!");

        ResolveUltimateEffect(player, enemy, character.data);

        bool isDiscardEffect =
            character.data.ultimateEffect == UltimateEffect.DealDamageDiscard ||
            character.data.ultimateEffect == UltimateEffect.DealDamageDiscardAll;

        if (!isDiscardEffect)
        {
            GameUIManager.Instance?.RefreshSP();
            BattleFieldUI.Instance?.RefreshUltimateButtons();

            bool dealsDamage =
                character.data.ultimateEffect == UltimateEffect.DealDamage ||
                character.data.ultimateEffect == UltimateEffect.DealDamageScaled ||
                character.data.ultimateEffect == UltimateEffect.DealDamageAll;

            if (dealsDamage && _pendingDamage > 0)
            {
                _isPlayerAttacking = true;
                CheckAndTriggerQTE(player, QTECondition.AllyUsedSkill);
                AskForDodge(isPlayerAttacking: true);
            }
            else
            {
                CheckAndTriggerQTE(player, QTECondition.AllyUsedSkill);
            }
        }
    }

    void ResolveUltimateEffect(PlayerState caster, PlayerState target, CardData cardData)
    {
        var character = caster.mainCharacter;

        switch (cardData.ultimateEffect)
        {
            case UltimateEffect.DealDamage:
                _pendingDamage = cardData.ultimateDamage;
                Debug.Log($"Skill Tất Sát: Gây {_pendingDamage} damage!");
                break;

            case UltimateEffect.DealDamageScaled:
                _pendingDamage = cardData.ultimateDamage + character.CurrentAttack;
                Debug.Log($"Skill Tất Sát: Gây {_pendingDamage} damage (ATK scaled)!");
                break;

            case UltimateEffect.DealDamageAll:
                foreach (var c in target.GetAllAlive())
                    c.TakeDamage(cardData.ultimateDamage);
                Debug.Log($"Skill Tất Sát: Gây {cardData.ultimateDamage} damage tất cả địch!");
                BattleFieldUI.Instance?.UpdateEnemyHP();
                HandleMultipleDeaths(target, caster);
                _pendingDamage = 0;
                break;

            case UltimateEffect.DealDamageDiscard:
                int baseDmg = cardData.ultimateDamage;
                int maxDiscard = cardData.ultimateValue == 0
                                 ? playerDeck.Hand.Count
                                 : cardData.ultimateValue;

                player.GainSP(cardData.ultimateSPCost);

                DiscardSelectUI.Instance?.Show(
                    new List<CardData>(playerDeck.Hand),
                    $"Chọn bài bỏ — Damage cơ bản: {baseDmg}",
                    minDiscard: 0,
                    maxDiscard: maxDiscard,
                    onConfirm: (selectedCards) =>
                    {
                        player.SpendSP(cardData.ultimateSPCost);

                        foreach (var c in selectedCards)
                        {
                            playerDeck.PlayCard(c);
                            HandUIManager.Instance?.RemoveCardFromHandByData(c);
                        }

                        _pendingDamage = baseDmg + selectedCards.Count;
                        _isPlayerAttacking = true;

                        Debug.Log($"Skill Tất Sát: Bỏ {selectedCards.Count} lá, " +
                                  $"gây {_pendingDamage} damage!");

                        DeckAreaUI.Instance?.Refresh();
                        DiscardPileUI.Instance?.RefreshPlayer();
                        GameUIManager.Instance?.RefreshSP();
                        BattleFieldUI.Instance?.RefreshUltimateButtons();

                        CheckAndTriggerQTE(player, QTECondition.AllyUsedSkill);
                        AskForDodge(isPlayerAttacking: true);
                    },
                    onCancel: () =>
                    {
                        Debug.Log("Huỷ Skill Tất Sát!");
                        GameUIManager.Instance?.RefreshSP();
                        BattleFieldUI.Instance?.RefreshUltimateButtons();
                    }
                );
                _pendingDamage = 0;
                break;

            case UltimateEffect.DealDamageDiscardAll:
                int baseDmgAll = cardData.ultimateDamage;
                int maxDiscardAll = cardData.ultimateValue == 0
                                    ? playerDeck.Hand.Count
                                    : cardData.ultimateValue;

                player.GainSP(cardData.ultimateSPCost);

                DiscardSelectUI.Instance?.Show(
                    new List<CardData>(playerDeck.Hand),
                    $"Chọn bài bỏ — Damage = ATK({character.CurrentAttack}) + số lá bỏ",
                    minDiscard: 1,
                    maxDiscard: maxDiscardAll,
                    onConfirm: (selectedCards) =>
                    {
                        player.SpendSP(cardData.ultimateSPCost);

                        foreach (var c in selectedCards)
                        {
                            playerDeck.PlayCard(c);
                            HandUIManager.Instance?.RemoveCardFromHandByData(c);
                        }

                        int dmgAll = character.CurrentAttack + selectedCards.Count;

                        foreach (var c in target.GetAllAlive())
                            c.TakeDamage(dmgAll);

                        Debug.Log($"Skill Tất Sát: Bỏ {selectedCards.Count} lá, " +
                                  $"gây {dmgAll} damage tất cả địch!");

                        DeckAreaUI.Instance?.Refresh();
                        DiscardPileUI.Instance?.RefreshPlayer();
                        GameUIManager.Instance?.RefreshSP();
                        BattleFieldUI.Instance?.RefreshAll();
                        BattleFieldUI.Instance?.RefreshUltimateButtons();

                        HandleMultipleDeaths(target, caster);
                    },
                    onCancel: () =>
                    {
                        Debug.Log("Huỷ Skill Tất Sát!");
                        GameUIManager.Instance?.RefreshSP();
                        BattleFieldUI.Instance?.RefreshUltimateButtons();
                    }
                );
                _pendingDamage = 0;
                break;

            case UltimateEffect.HealSelf:
                character.Heal(cardData.ultimateDamage);
                Debug.Log($"Skill Tất Sát: Hồi {cardData.ultimateDamage} HP!");
                BattleFieldUI.Instance?.UpdatePlayerHP();
                _pendingDamage = 0;
                break;

            case UltimateEffect.HealAll:
                foreach (var c in caster.GetAllAlive())
                    c.Heal(cardData.ultimateDamage);
                Debug.Log($"Skill Tất Sát: Hồi {cardData.ultimateDamage} HP tất cả!");
                BattleFieldUI.Instance?.UpdatePlayerHP();
                _pendingDamage = 0;
                break;

            case UltimateEffect.DrawCards:
                for (int i = 0; i < cardData.ultimateDamage; i++)
                {
                    var drawn = playerDeck.DrawOne();
                    if (drawn != null)
                        HandUIManager.Instance?.AddCardToHand(drawn);
                }
                Debug.Log($"Skill Tất Sát: Rút {cardData.ultimateDamage} lá!");
                DeckAreaUI.Instance?.Refresh();
                _pendingDamage = 0;
                break;

            case UltimateEffect.GainSP:
                caster.GainSP(cardData.ultimateDamage);
                Debug.Log($"Skill Tất Sát: Hồi {cardData.ultimateDamage} SP!");
                BattleFieldUI.Instance?.RefreshUltimateButtons();
                _pendingDamage = 0;
                break;

            case UltimateEffect.DrainEnemySP:
                target.SpendSP(cardData.ultimateDamage);
                Debug.Log($"Skill Tất Sát: Trừ {cardData.ultimateDamage} SP địch!");
                _pendingDamage = 0;
                break;

            case UltimateEffect.BuffAttack:
                character.tempAttackBuff += cardData.ultimateDamage;
                Debug.Log($"Skill Tất Sát: Tăng ATK +{cardData.ultimateDamage} lượt này!");
                _pendingDamage = 0;
                break;

            case UltimateEffect.BuffAttackAll:
                foreach (var c in caster.GetAllAlive())
                    c.tempAttackBuff += cardData.ultimateDamage;
                Debug.Log($"Skill Tất Sát: Tăng ATK +{cardData.ultimateDamage} tất cả lượt này!");
                _pendingDamage = 0;
                break;

            case UltimateEffect.DebuffEnemyAttack:
                target.mainCharacter.attackBuff -= cardData.ultimateDamage;
                Debug.Log($"Skill Tất Sát: Giảm ATK địch -{cardData.ultimateDamage}!");
                _pendingDamage = 0;
                break;

            case UltimateEffect.ForceSwap:
                var enemyReserves = new List<CharacterInstance>();
                if (target.reserveLeft != null && !target.reserveLeft.isDead)
                    enemyReserves.Add(target.reserveLeft);
                if (target.reserveRight != null && !target.reserveRight.isDead)
                    enemyReserves.Add(target.reserveRight);

                if (enemyReserves.Count > 0)
                {
                    bool swapLeft = enemyReserves[0] == target.reserveLeft;
                    target.SwapMainWith(swapLeft, isQTE: true);
                    Debug.Log($"Skill Tất Sát: Cưỡng chế đổi chỗ địch!");
                    BattleFieldUI.Instance?.RefreshEnemy();
                }
                _pendingDamage = 0;
                break;
        }
    }

    public void PlayerUpgradeCharacter(CardData upgradeCard)
    {
        if (currentState != GameState.PlayerTurn) return;
        if (upgradeCard.cardType != CardType.CharacterUpgrade) return;

        var slot = GetSlotOfCharacter(player, upgradeCard.baseCharacter);
        if (slot == null)
        {
            Debug.Log("Nhân vật cơ bản không có trên sân!");
            return;
        }
        if (!player.SpendSP(upgradeCard.upgradeSPCost))
        {
            Debug.Log("Không đủ SP để tiến cấp!");
            return;
        }

        int currentHP = slot.currentHP;
        slot.data = upgradeCard;
        slot.currentHP = Mathf.Min(currentHP, upgradeCard.maxHP);

        playerDeck.PlayCard(upgradeCard, removeFromGame: true);
        Debug.Log($"Tiến cấp thành công: {upgradeCard.cardName}!");

        BattleFieldUI.Instance?.RefreshPlayer();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        GameUIManager.Instance?.RefreshSP();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.RefreshPlayer();
        HandUIManager.Instance?.RefreshAllHighlights();
    }

    public void EndPlayerTurn()
    {
        if (currentState != GameState.PlayerTurn) return;

        int handCount = playerDeck.HandCount;
        if (handCount > DeckManager.MaxHandSize)
        {
            int mustDiscard = handCount - DeckManager.MaxHandSize;
            DiscardSelectUI.Instance?.Show(
                new List<CardData>(playerDeck.Hand),
                $"Chọn {mustDiscard} lá bài để bỏ cuối lượt",
                minDiscard: mustDiscard,
                maxDiscard: mustDiscard,
                onConfirm: (selected) =>
                {
                    foreach (var c in selected)
                    {
                        playerDeck.PlayCard(c);
                        HandUIManager.Instance?.RemoveCardFromHandByData(c);
                    }
                    DeckAreaUI.Instance?.Refresh();
                    DiscardPileUI.Instance?.RefreshPlayer();
                    Debug.Log($"Đã bỏ {selected.Count} lá bài cuối lượt!");
                    StartEnemyTurn();
                }
            );
        }
        else
        {
            StartEnemyTurn();
        }
    }

    void StartEnemyTurn()
    {
        ResetAllQTE(player);
        ResetAllQTE(enemy);
        BattleFieldUI.Instance?.RefreshQTEButtons();
        GameUIManager.Instance?.RefreshButtons();
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.RefreshPlayer();
        StartCoroutine(EnemyTurn());
    }

    // ==================== QTE SYSTEM ====================

    void CheckAndTriggerQTE(PlayerState target, QTECondition condition)
    {
        var reserves = new List<CharacterInstance>();
        if (target.reserveLeft != null &&
            target.reserveLeft.CheckQTECondition(condition))
            reserves.Add(target.reserveLeft);
        if (target.reserveRight != null &&
            target.reserveRight.CheckQTECondition(condition))
            reserves.Add(target.reserveRight);

        foreach (var r in reserves)
            r.SetQTEReady(true);

        BattleFieldUI.Instance?.RefreshQTEButtons();

        if (reserves.Count > 0)
            Debug.Log("QTE sẵn sàng! Bấm nút Q để kích hoạt.");
    }

    public void PlayerUseQTE(CharacterInstance character)
    {
        if (currentState == GameState.GameOver) return;
        if (!character.isQTEReady) return;
        ExecuteQTE(player, character);
    }

    void ExecuteQTE(PlayerState owner, CharacterInstance character)
    {
        if (character.data.qteLimitOnce)
            character.hasUsedQTEThisTurn = true;

        character.isQTEReady = false;

        Debug.Log($"QTE: {character.data.cardName} kích hoạt!");

        bool isLeft = character.position == SlotPosition.ReserveLeft;
        owner.SwapMainWith(isLeft, isQTE: true);

        ResolveQTEEffect(owner, character.data);

        ResetAllQTE(player);
        ResetAllQTE(enemy);

        BattleFieldUI.Instance?.RefreshQTEButtons();
        BattleFieldUI.Instance?.RefreshAll();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        GameUIManager.Instance?.RefreshAll();
    }

    void ResolveQTEEffect(PlayerState owner, CardData cardData)
    {
        switch (cardData.qteEffect)
        {
            case QTEEffect.GainSP:
                owner.GainSP(cardData.qteValue);
                Debug.Log($"QTE: Hồi {cardData.qteValue} SP!");
                BattleFieldUI.Instance?.RefreshUltimateButtons();
                break;

            case QTEEffect.DealDamage:
                var target = owner == player ? enemy : player;
                target.mainCharacter.TakeDamage(cardData.qteValue);
                Debug.Log($"QTE: Gây {cardData.qteValue} damage!");
                BattleFieldUI.Instance?.UpdateEnemyHP();
                if (target.mainCharacter.isDead)
                    HandleCharacterDeath(target, owner);
                break;

            case QTEEffect.DealDamageAll:
                var targetAll = owner == player ? enemy : player;
                foreach (var c in targetAll.GetAllAlive())
                    c.TakeDamage(cardData.qteValue);
                Debug.Log($"QTE: Gây {cardData.qteValue} damage cho tất cả địch!");
                BattleFieldUI.Instance?.RefreshAll();
                HandleMultipleDeaths(targetAll, owner);
                break;

            case QTEEffect.HealAlly:
                owner.mainCharacter.Heal(cardData.qteValue);
                Debug.Log($"QTE: Hồi {cardData.qteValue} HP!");
                break;

            case QTEEffect.DrawCard:
                if (cardData.qteLimitOnce &&
                    owner.mainCharacter.hasDrawnCardByQTEThisTurn)
                {
                    Debug.Log("Đã rút bài bằng QTE lượt này rồi!");
                    break;
                }
                for (int i = 0; i < cardData.qteValue; i++)
                {
                    var drawn = playerDeck.DrawOne();
                    if (drawn != null)
                        HandUIManager.Instance?.AddCardToHand(drawn);
                }
                if (cardData.qteLimitOnce)
                    owner.mainCharacter.hasDrawnCardByQTEThisTurn = true;
                HandUIManager.Instance?.RefreshAllHighlights();
                DeckAreaUI.Instance?.Refresh();
                Debug.Log($"QTE: Rút thêm {cardData.qteValue} lá!");
                break;

            case QTEEffect.BuffAttack:
                owner.mainCharacter.tempAttackBuff += cardData.qteValue;
                Debug.Log($"QTE: Tăng ATK +{cardData.qteValue} lượt này!");
                break;
        }
    }

    void ResetAllQTE(PlayerState state)
    {
        if (state.reserveLeft != null) state.reserveLeft.isQTEReady = false;
        if (state.reserveRight != null) state.reserveRight.isQTEReady = false;
    }

    // ==================== DODGE SYSTEM ====================

    void AskForDodge(bool isPlayerAttacking)
    {
        _isPlayerAttacking = isPlayerAttacking;
        currentState = GameState.WaitingDodge;

        GameUIManager.Instance?.RefreshButtons();

        var defender = isPlayerAttacking ? enemy : player;

        if (defender == enemy)
            StartCoroutine(AIDecideDodge());
        else
        {
            var dodgeCards = playerDeck.Hand
                .FindAll(c => c.cardType == CardType.Dodge);
            DodgePopupUI.Instance?.ShowDodgePopup(_pendingDamage, dodgeCards);
        }
    }

    IEnumerator AIDecideDodge()
    {
        yield return new WaitForSeconds(0.8f);

        var dodgeCard = enemyDeck.Hand
            .FirstOrDefault(c => c.cardType == CardType.Dodge);

        bool willDodge = dodgeCard != null && Random.value < 0.7f;

        if (willDodge)
        {
            enemyDeck.PlayCard(dodgeCard);
            EnemyHandUI.Instance?.RemoveCardBack();
            Debug.Log("Địch né thành công!");
            DiscardPileUI.Instance?.RefreshEnemy();
            AfterDodgeDecision(dodged: true);
        }
        else
        {
            AfterDodgeDecision(dodged: false);
        }
    }

    public void PlayerUseDodge(CardData dodgeCard)
    {
        if (currentState != GameState.WaitingDodge) return;
        playerDeck.PlayCard(dodgeCard);
        Debug.Log("Né thành công!");
        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.RefreshPlayer();
        AfterDodgeDecision(dodged: true);
    }

    public void PlayerSkipDodge()
    {
        if (currentState != GameState.WaitingDodge) return;
        AfterDodgeDecision(dodged: false);
    }

    void AfterDodgeDecision(bool dodged)
    {
        if (!dodged)
        {
            if (_isPlayerAttacking)
            {
                if (_pendingDamage > 0)
                {
                    enemy.mainCharacter.TakeDamage(_pendingDamage);
                    Debug.Log($"{enemy.mainCharacter.data.cardName} nhận " +
                              $"{_pendingDamage} damage — " +
                              $"HP: {enemy.mainCharacter.currentHP}/" +
                              $"{enemy.mainCharacter.data.maxHP}");

                    BattleFieldUI.Instance?.UpdateEnemyHP();

                    if (enemy.mainCharacter.isDead)
                        HandleCharacterDeath(enemy, player);
                }
            }
            else
            {
                player.mainCharacter.TakeDamage(_pendingDamage);
                Debug.Log($"{player.mainCharacter.data.cardName} nhận " +
                          $"{_pendingDamage} damage — " +
                          $"HP: {player.mainCharacter.currentHP}/" +
                          $"{player.mainCharacter.data.maxHP}");

                BattleFieldUI.Instance?.UpdatePlayerHP();

                if (player.mainCharacter.isDead)
                    HandleCharacterDeath(player, enemy);
            }
        }

        DeckAreaUI.Instance?.Refresh();
        DiscardPileUI.Instance?.Refresh();
        BattleFieldUI.Instance?.RefreshUltimateButtons();

        if (!CheckGameOver())
        {
            if (_isPlayerAttacking)
            {
                currentState = GameState.PlayerTurn;
                GameUIManager.Instance?.RefreshAll();
            }
            else
            {
                // Set về EnemyTurn để coroutine tiếp tục vòng lặp
                currentState = GameState.EnemyTurn;
                GameUIManager.Instance?.RefreshAll();
            }
        }
    }

    // ==================== DEATH HANDLING ====================

    void HandleCharacterDeath(PlayerState loser, PlayerState scorer)
    {
        Debug.Log($"{loser.mainCharacter.data.cardName} đã bị hạ!");

        scorer.AddScore();
        Debug.Log($"{scorer.playerName} ghi điểm! " +
                  $"Score: {scorer.score}/{PlayerState.WinScore}");

        if (CheckGameOver()) return;

        loser.AutoSwapOnDeath();

        if (loser.mainCharacter != null)
            Debug.Log($"{loser.mainCharacter.data.cardName} lên chính!");

        BattleFieldUI.Instance?.RefreshAll();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        GameUIManager.Instance?.RefreshAll();
    }

    void HandleMultipleDeaths(PlayerState loser, PlayerState scorer)
    {
        bool mainDead = loser.mainCharacter?.isDead == true;
        bool leftDead = loser.reserveLeft?.isDead == true;
        bool rightDead = loser.reserveRight?.isDead == true;

        if (!mainDead && !leftDead && !rightDead) return;

        bool allThreeDead = mainDead && leftDead && rightDead;

        if (allThreeDead)
        {
            var deadNames = new List<string>();
            if (loser.mainCharacter != null) deadNames.Add(loser.mainCharacter.data.cardName);
            if (loser.reserveLeft != null) deadNames.Add(loser.reserveLeft.data.cardName);
            if (loser.reserveRight != null) deadNames.Add(loser.reserveRight.data.cardName);

            foreach (var name in deadNames)
            {
                scorer.AddScore();
                Debug.Log($"{name} đã bị hạ! Score: {scorer.score}/{PlayerState.WinScore}");
                if (CheckGameOver()) return;
            }

            loser.mainCharacter?.RestoreFullHP();
            loser.mainCharacter?.ResetTempBuffs();
            loser.reserveLeft?.RestoreFullHP();
            loser.reserveLeft?.ResetTempBuffs();
            loser.reserveRight?.RestoreFullHP();
            loser.reserveRight?.ResetTempBuffs();

            Debug.Log("Tất cả địch bị hạ — hồi đầy HP!");
        }
        else
        {
            if (leftDead && loser.reserveLeft != null)
            {
                scorer.AddScore();
                Debug.Log($"{loser.reserveLeft.data.cardName} đã bị hạ! " +
                          $"Score: {scorer.score}/{PlayerState.WinScore}");
                loser.reserveLeft.RestoreFullHP();
                loser.reserveLeft.ResetTempBuffs();
                if (CheckGameOver()) return;
            }

            if (rightDead && loser.reserveRight != null)
            {
                scorer.AddScore();
                Debug.Log($"{loser.reserveRight.data.cardName} đã bị hạ! " +
                          $"Score: {scorer.score}/{PlayerState.WinScore}");
                loser.reserveRight.RestoreFullHP();
                loser.reserveRight.ResetTempBuffs();
                if (CheckGameOver()) return;
            }

            if (mainDead)
            {
                scorer.AddScore();
                Debug.Log($"{loser.mainCharacter.data.cardName} đã bị hạ! " +
                          $"Score: {scorer.score}/{PlayerState.WinScore}");
                if (CheckGameOver()) return;

                loser.AutoSwapOnDeath();

                if (loser.mainCharacter != null)
                    Debug.Log($"{loser.mainCharacter.data.cardName} lên chính!");
            }
        }

        BattleFieldUI.Instance?.RefreshAll();
        BattleFieldUI.Instance?.RefreshUltimateButtons();
        GameUIManager.Instance?.RefreshAll();
    }

    // ==================== ENEMY TURN ====================

    IEnumerator EnemyTurn()
    {
        currentState = GameState.EnemyTurn;
        yield return new WaitForSeconds(1f);

        enemy.OnTurnStart();

        var drawn = enemyDeck.DrawForTurnStart();
        Debug.Log($"Enemy rút {drawn.Count} lá");

        EnemyHandUI.Instance?.RefreshHand(enemyDeck.HandCount);
        DeckAreaUI.Instance?.Refresh();

        yield return new WaitForSeconds(0.5f);

        bool attackedAtLeastOnce = false;

        while (true)
        {
            if (currentState == GameState.GameOver) yield break;

            var attackCard = enemyDeck.Hand
                .FirstOrDefault(c => c.cardType == CardType.Attack);

            if (attackCard == null) break;

            enemyDeck.PlayCard(attackCard);
            enemy.GainSP();

            EnemyHandUI.Instance?.RemoveCardBack();
            DeckAreaUI.Instance?.Refresh();
            DiscardPileUI.Instance?.RefreshEnemy();

            _pendingDamage = enemy.mainCharacter.CurrentAttack;
            _isPlayerAttacking = false;
            attackedAtLeastOnce = true;

            Debug.Log($"Enemy tấn công — ATK: {_pendingDamage}");
            GameUIManager.Instance?.RefreshSP();

            CheckAndTriggerQTE(player, QTECondition.EnemyAttacked);
            AskForDodge(isPlayerAttacking: false);

            // Chờ player xử lý dodge xong rồi mới tấn công tiếp
            yield return new WaitUntil(() =>
                currentState == GameState.EnemyTurn ||
                currentState == GameState.GameOver);

            if (currentState == GameState.GameOver) yield break;

            yield return new WaitForSeconds(0.5f);
        }

        if (!attackedAtLeastOnce)
            Debug.Log("Enemy không có thẻ tấn công!");

        if (currentState != GameState.GameOver)
            StartPlayerTurn();
    }

    // ==================== SPELL SYSTEM ====================

    void ResolveSpell(CardData card, PlayerState caster, PlayerState target)
    {
        switch (card.spellEffect)
        {
            case SpellEffect.DrawCards:
                for (int i = 0; i < card.spellValue; i++)
                {
                    var drawn = playerDeck.DrawOne();
                    if (drawn != null)
                        HandUIManager.Instance?.AddCardToHand(drawn);
                }
                Debug.Log($"Rút thêm {card.spellValue} lá!");
                DeckAreaUI.Instance?.Refresh();
                break;

            case SpellEffect.DealDamageOne:
                target.mainCharacter.TakeDamage(card.spellValue);
                Debug.Log($"Gây {card.spellValue} damage!");
                BattleFieldUI.Instance?.UpdateEnemyHP();
                if (target.mainCharacter.isDead)
                    HandleCharacterDeath(target, caster);
                break;

            case SpellEffect.DealDamageAll:
                foreach (var c in target.GetAllAlive())
                    c.TakeDamage(card.spellValue);
                Debug.Log($"Gây {card.spellValue} damage cho tất cả địch!");
                BattleFieldUI.Instance?.UpdateEnemyHP();
                HandleMultipleDeaths(target, caster);
                break;

            case SpellEffect.HealOne:
                caster.mainCharacter.Heal(card.spellValue);
                Debug.Log($"Hồi {card.spellValue} HP!");
                BattleFieldUI.Instance?.UpdatePlayerHP();
                break;

            case SpellEffect.HealAll:
                foreach (var c in caster.GetAllAlive())
                    c.Heal(card.spellValue);
                Debug.Log($"Hồi {card.spellValue} HP tất cả đồng đội!");
                BattleFieldUI.Instance?.UpdatePlayerHP();
                break;

            case SpellEffect.GainSP:
                caster.GainSP(card.spellValue);
                Debug.Log($"Hồi {card.spellValue} SP!");
                BattleFieldUI.Instance?.RefreshUltimateButtons();
                break;

            case SpellEffect.DrainEnemySP:
                target.SpendSP(card.spellValue);
                Debug.Log($"Trừ {card.spellValue} SP của địch!");
                GameUIManager.Instance?.RefreshSP();
                break;

            case SpellEffect.BuffAttack:
                caster.mainCharacter.tempAttackBuff += card.spellValue;
                Debug.Log($"Tăng ATK +{card.spellValue} lượt này!");
                BattleFieldUI.Instance?.RefreshAll();
                break;

            case SpellEffect.BuffAttackAll:
                foreach (var c in caster.GetAllAlive())
                    c.tempAttackBuff += card.spellValue;
                Debug.Log($"Tăng ATK +{card.spellValue} tất cả đồng đội lượt này!");
                BattleFieldUI.Instance?.RefreshAll();
                break;

            case SpellEffect.DebuffEnemyAttack:
                target.mainCharacter.attackBuff -= card.spellValue;
                Debug.Log($"Giảm ATK địch -{card.spellValue}!");
                BattleFieldUI.Instance?.RefreshAll();
                break;

            case SpellEffect.GainSPOnSwap:
                caster.mainCharacter.hasGainSPOnSwap = true;
                Debug.Log("Kích hoạt Luân Chuyển Hiệu Quả!");
                break;

            case SpellEffect.ForceSwap:
                var reserves = new List<CharacterInstance>();
                if (target.reserveLeft != null && !target.reserveLeft.isDead)
                    reserves.Add(target.reserveLeft);
                if (target.reserveRight != null && !target.reserveRight.isDead)
                    reserves.Add(target.reserveRight);
                if (reserves.Count > 0)
                {
                    bool swapLeft = reserves[0] == target.reserveLeft;
                    target.SwapMainWith(swapLeft, isQTE: true);
                    Debug.Log("Cưỡng Chế Đổi Chỗ!");
                    BattleFieldUI.Instance?.RefreshEnemy();
                }
                break;

            case SpellEffect.FetchCharacter:
                var fetchCards = playerDeck.GetAllCharacterUpgradeCards();
                if (fetchCards.Count == 0)
                {
                    Debug.Log("Không có thẻ nhân vật tiến cấp trong bộ bài!");
                    break;
                }
                DiscardSelectUI.Instance?.Show(
                    fetchCards,
                    "Chọn 1 thẻ nhân vật tiến cấp để rút lên tay",
                    minDiscard: 1,
                    maxDiscard: 1,
                    onConfirm: (selected) =>
                    {
                        foreach (var c in selected)
                        {
                            playerDeck.FetchCardToHand(c);
                            HandUIManager.Instance?.AddCardToHand(c);
                        }
                        HandUIManager.Instance?.RefreshAllHighlights();
                        DeckAreaUI.Instance?.Refresh();
                        Debug.Log($"Tiếp Tế: Rút {selected[0].cardName} lên tay!");
                    }
                );
                break;

            case SpellEffect.DealDamageDiscard:
                int baseDmg = card.spellValue;
                int maxDiscard = playerDeck.Hand.Count;
                DiscardSelectUI.Instance?.Show(
                    new List<CardData>(playerDeck.Hand),
                    $"Chọn bài bỏ — Damage cơ bản: {baseDmg}",
                    minDiscard: 0,
                    maxDiscard: maxDiscard,
                    onConfirm: (selected) =>
                    {
                        foreach (var c in selected)
                        {
                            playerDeck.PlayCard(c);
                            HandUIManager.Instance?.RemoveCardFromHandByData(c);
                        }
                        int dmg = baseDmg + selected.Count;
                        target.mainCharacter.TakeDamage(dmg);
                        Debug.Log($"Bỏ {selected.Count} lá, gây {dmg} damage!");
                        BattleFieldUI.Instance?.UpdateEnemyHP();
                        DeckAreaUI.Instance?.Refresh();
                        DiscardPileUI.Instance?.RefreshPlayer();
                        if (target.mainCharacter.isDead)
                            HandleCharacterDeath(target, caster);
                    }
                );
                break;

            case SpellEffect.DrainEnemyCard:
                Debug.Log("Trừ bài địch — chưa implement!");
                break;

            case SpellEffect.GainSPPerDiscard:
                Debug.Log("Hồi SP theo bài bỏ — chưa implement!");
                break;

            case SpellEffect.ScoutDeck:
                Debug.Log("Nhận Định Hướng — chưa implement!");
                break;
        }
    }

    // ==================== HELPERS ====================

    CharacterInstance GetSlotOfCharacter(PlayerState state, CardData characterData)
    {
        if (state.mainCharacter?.data == characterData) return state.mainCharacter;
        if (state.reserveLeft?.data == characterData) return state.reserveLeft;
        if (state.reserveRight?.data == characterData) return state.reserveRight;
        return null;
    }

    bool CheckGameOver()
    {
        if (player.HasWon)
        {
            currentState = GameState.GameOver;
            Debug.Log("THẮNG RỒI!");
            GameUIManager.Instance?.RefreshButtons();
            GameOverUI.Instance?.ShowVictory(player.score, enemy.score);
            return true;
        }
        if (enemy.HasWon)
        {
            currentState = GameState.GameOver;
            Debug.Log("THUA RỒI!");
            GameUIManager.Instance?.RefreshButtons();
            GameOverUI.Instance?.ShowDefeat(player.score, enemy.score);
            return true;
        }
        return false;
    }
}