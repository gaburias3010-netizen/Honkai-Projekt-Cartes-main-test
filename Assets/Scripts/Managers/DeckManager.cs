using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    [Header("Bộ bài khởi đầu")]
    public CardData[] startingDeck;

    private List<CardData> _deck = new();
    private List<CardData> _discard = new();
    private List<CardData> _hand = new();

    public int DeckCount => _deck.Count;
    public int DiscardCount => _discard.Count;
    public int HandCount => _hand.Count;
    public List<CardData> Hand => _hand;
    public List<CardData> DiscardPile => _discard;

    public const int MaxHandSize = 6;
    public const int DrawPerTurn = 2;

    void Awake()
    {
        InitializeDeck();
    }

    void InitializeDeck()
    {
        _deck.Clear();

        foreach (var card in startingDeck)
        {
            if (card.cardType != CardType.Character)
                _deck.Add(card);
        }

        Shuffle(_deck);
        Debug.Log($"Bộ bài đã khởi tạo: {_deck.Count} lá");
    }

    public List<CardData> DrawOpeningHand()
    {
        var drawn = new List<CardData>();
        for (int i = 0; i < 5; i++)
        {
            var card = DrawOne();
            if (card != null) drawn.Add(card);
        }
        return drawn;
    }

    public List<CardData> DrawForTurnStart()
    {
        var drawn = new List<CardData>();
        for (int i = 0; i < DrawPerTurn; i++)
        {
            var card = DrawOne();
            if (card != null) drawn.Add(card);
        }
        return drawn;
    }

    public CardData DrawOne()
    {
        if (_deck.Count == 0)
        {
            if (_discard.Count == 0)
            {
                Debug.Log("Không còn bài để rút!");
                return null;
            }
            _deck.AddRange(_discard);
            _discard.Clear();
            Shuffle(_deck);
            Debug.Log("Bộ bài đã được trộn lại từ khu bài bỏ!");
        }

        var drawn = _deck[0];
        _deck.RemoveAt(0);
        _hand.Add(drawn);
        return drawn;
    }

    public bool PlayCard(CardData card, bool removeFromGame = false)
    {
        if (!_hand.Contains(card))
        {
            Debug.Log("Lá bài không có trong tay!");
            return false;
        }

        _hand.Remove(card);

        if (removeFromGame ||
            (card.cardType == CardType.Spell &&
             card.spellEffect == SpellEffect.FetchCharacter))
        {
            Debug.Log($"{card.cardName} bị loại khỏi trận đấu!");
            return true;
        }

        _discard.Add(card);
        return true;
    }

    public void AddToHand(CardData card)
    {
        if (_hand.Count >= MaxHandSize)
        {
            Debug.Log("Tay đã đầy, không thể thêm bài!");
            return;
        }
        _hand.Add(card);
    }

    public List<CardData> GetExcessCards()
    {
        if (_hand.Count <= MaxHandSize) return new List<CardData>();
        return _hand.GetRange(MaxHandSize, _hand.Count - MaxHandSize);
    }

    public void DiscardExcess(List<CardData> cards)
    {
        foreach (var card in cards)
        {
            _hand.Remove(card);
            _discard.Add(card);
        }
    }

    public List<CardData> GetAllCharacterCards()
    {
        var result = new List<CardData>();
        foreach (var card in _deck)
            if (card.cardType == CardType.Character ||
                card.cardType == CardType.CharacterUpgrade)
                result.Add(card);
        foreach (var card in _discard)
            if (card.cardType == CardType.Character ||
                card.cardType == CardType.CharacterUpgrade)
                result.Add(card);
        return result;
    }

    // Lấy tất cả CharacterUpgrade từ deck và discard
    public List<CardData> GetAllCharacterUpgradeCards()
    {
        var result = new List<CardData>();
        foreach (var card in _deck)
            if (card.cardType == CardType.CharacterUpgrade)
                result.Add(card);
        foreach (var card in _discard)
            if (card.cardType == CardType.CharacterUpgrade)
                result.Add(card);
        return result;
    }

    // Kéo 1 lá từ deck hoặc discard lên tay
    public void FetchCardToHand(CardData card)
    {
        if (_deck.Remove(card))
        {
            _hand.Add(card);
            Debug.Log($"Rút {card.cardName} từ deck lên tay!");
            return;
        }
        if (_discard.Remove(card))
        {
            _hand.Add(card);
            Debug.Log($"Rút {card.cardName} từ bài bỏ lên tay!");
        }
    }

    public List<CardData> PeekTop4()
    {
        var result = new List<CardData>();
        for (int i = 0; i < Mathf.Min(4, _deck.Count); i++)
            result.Add(_deck[i]);
        return result;
    }

    public void RemoveFromDeck(CardData card)
    {
        _deck.Remove(card);
    }

    void Shuffle(List<CardData> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}