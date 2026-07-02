using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum CardTab { Character, Spell, Action }

public class DeckEditUI : MonoBehaviour
{
    [Header("Header")]
    public TMP_InputField deckNameInput;
    public TMP_Text cardCountText;
    public Button btnSave;
    public Button btnBackToSelect;

    [Header("Tab")]
    public Button btnTabCharacter;
    public Button btnTabSpell;
    public Button btnTabAction;

    [Header("Card List")]
    public Transform cardListContent;

    [Header("Deck List")]
    public Transform deckContent;
    public TMP_Text deckInfoText;

    [Header("References")]
    public GameObject cardPrefab;
    public CardData[] allCards;

    private List<CardData> _currentDeck = new();
    private CardTab _currentTab = CardTab.Character;
    public int _deckIndex = 0;
    private const int MaxDeckSize = 40;

    void Start()
    {
        btnSave.onClick.AddListener(OnSave);
        btnBackToSelect.onClick.AddListener(OnBackToSelect);

        btnTabCharacter.onClick.AddListener(() => SwitchTab(CardTab.Character));
        btnTabSpell.onClick.AddListener(() => SwitchTab(CardTab.Spell));
        btnTabAction.onClick.AddListener(() => SwitchTab(CardTab.Action));
    }

    public void LoadDeck(int deckIndex)
    {
        _deckIndex = deckIndex;
        _currentDeck.Clear();

        var savedDeck = PlayerDataManager.Instance?.GetDeck(deckIndex);
        if (savedDeck != null)
        {
            foreach (var cardName in savedDeck)
            {
                var card = System.Array.Find(allCards, c => c.cardName == cardName);
                if (card != null) _currentDeck.Add(card);
            }
        }

        string deckName = PlayerDataManager.Instance?.GetDeckName(deckIndex)
                          ?? $"Bộ Bài {deckIndex + 1}";
        deckNameInput.text = deckName;

        _currentTab = CardTab.Character;
        SwitchTab(CardTab.Character);
        RefreshDeckView();

        btnTabCharacter.onClick.Invoke();
    }

    void SwitchTab(CardTab tab)
    {
        _currentTab = tab;
        RefreshCardList();

        btnTabCharacter.GetComponent<Image>().color =
            tab == CardTab.Character ? new Color(0.2f, 0.6f, 1f) : new Color(0.15f, 0.15f, 0.25f);
        btnTabSpell.GetComponent<Image>().color =
            tab == CardTab.Spell ? new Color(0.2f, 0.6f, 1f) : new Color(0.15f, 0.15f, 0.25f);
        btnTabAction.GetComponent<Image>().color =
            tab == CardTab.Action ? new Color(0.2f, 0.6f, 1f) : new Color(0.15f, 0.15f, 0.25f);
    }

    void RefreshCardList()
    {
        foreach (Transform child in cardListContent)
            Destroy(child.gameObject);

        if (allCards == null || allCards.Length == 0)
        {
            Debug.LogWarning("allCards trống — kéo CardData vào Inspector!");
            return;
        }

        foreach (var card in allCards)
        {
            if (card == null) continue;

            bool show = _currentTab switch
            {
                CardTab.Character => card.cardType == CardType.CharacterUpgrade ||
                                     card.cardType == CardType.Character,
                CardTab.Spell => card.cardType == CardType.Spell,
                CardTab.Action => card.cardType == CardType.Attack ||
                                     card.cardType == CardType.Dodge,
                _ => false
            };
            if (!show) continue;

            var go = Instantiate(cardPrefab, cardListContent);
            var display = go.GetComponent<CardDisplay>();
            display.Setup(new CardInstance(card));

            // Thêm hold detector để nhấn giữ xem thông tin
            var holdDetector = go.AddComponent<CardHoldDetector>();
            holdDetector.cardData = card;

            bool unlocked = PlayerDataManager.Instance != null
                              ? PlayerDataManager.Instance.IsCardUnlocked(card.cardName)
                              : true;
            int countInDeck = _currentDeck.FindAll(c => c == card).Count;
            int maxAllowed = GetMaxAllowed(card);

            var image = go.GetComponent<Image>();
            if (image != null)
            {
                if (!unlocked)
                    image.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                else if (countInDeck >= maxAllowed)
                    image.color = new Color(0.5f, 0.5f, 0.5f);
                else
                    image.color = Color.white;
            }

            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();

            if (!unlocked)
            {
                btn.interactable = false;
            }
            else
            {
                var capturedCard = card;
                btn.onClick.AddListener(() => AddCardToDeck(capturedCard));
            }
        }
    }

    void RefreshHighlightsOnly()
    {
        foreach (Transform child in cardListContent)
        {
            var display = child.GetComponent<CardDisplay>();
            if (display == null) continue;

            var card = display.Card.data;
            int countInDeck = _currentDeck.FindAll(c => c == card).Count;
            int maxAllowed = GetMaxAllowed(card);

            bool unlocked = PlayerDataManager.Instance != null
                            ? PlayerDataManager.Instance.IsCardUnlocked(card.cardName)
                            : true;

            var image = child.GetComponent<Image>();
            if (image != null)
            {
                if (!unlocked)
                    image.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                else if (countInDeck >= maxAllowed)
                    image.color = new Color(0.5f, 0.5f, 0.5f);
                else
                    image.color = Color.white;
            }

            var btn = child.GetComponent<Button>();
            if (btn != null)
                btn.interactable = unlocked && countInDeck < maxAllowed;
        }
    }

    void RefreshDeckView()
    {
        foreach (Transform child in deckContent)
            Destroy(child.gameObject);

        foreach (var card in _currentDeck)
        {
            var go = Instantiate(cardPrefab, deckContent);
            var display = go.GetComponent<CardDisplay>();
            display.Setup(new CardInstance(card));

            // Thêm hold detector để nhấn giữ xem thông tin
            var holdDetector = go.AddComponent<CardHoldDetector>();
            holdDetector.cardData = card;

            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();

            var capturedCard = card;
            btn.onClick.AddListener(() => RemoveCardFromDeck(capturedCard));
        }

        cardCountText.text = $"{_currentDeck.Count}/{MaxDeckSize}";

        int charCount = _currentDeck.FindAll(c => c.cardType == CardType.Character ||
                                                     c.cardType == CardType.CharacterUpgrade).Count;
        int spellCount = _currentDeck.FindAll(c => c.cardType == CardType.Spell).Count;
        int attackCount = _currentDeck.FindAll(c => c.cardType == CardType.Attack).Count;
        int dodgeCount = _currentDeck.FindAll(c => c.cardType == CardType.Dodge).Count;

        if (deckInfoText != null)
            deckInfoText.text = $"Nhân vật: {charCount}  |  Phép: {spellCount}  |  " +
                                $"Tấn công: {attackCount}  |  Né: {dodgeCount}";
    }

    void AddCardToDeck(CardData card)
    {
        if (_currentDeck.Count >= MaxDeckSize)
        {
            Debug.Log("Bộ bài đã đầy 40 lá!");
            return;
        }

        int countInDeck = _currentDeck.FindAll(c => c == card).Count;
        int maxAllowed = GetMaxAllowed(card);

        if (countInDeck >= maxAllowed)
        {
            Debug.Log($"Đã đủ số lượng {card.cardName}!");
            return;
        }

        _currentDeck.Add(card);
        RefreshDeckView();
        RefreshHighlightsOnly();
    }

    void RemoveCardFromDeck(CardData card)
    {
        _currentDeck.Remove(card);
        RefreshDeckView();
        RefreshHighlightsOnly();
    }

    int GetMaxAllowed(CardData card)
    {
        return card.cardType switch
        {
            CardType.CharacterUpgrade => 1,
            CardType.Character => 1,
            CardType.Attack => 15,
            CardType.Dodge => 8,
            CardType.Spell => 3,
            _ => 1
        };
    }

    void OnSave()
    {
        int characterCount = _currentDeck.FindAll(c => c.cardType == CardType.Character).Count;
        if (characterCount < 3)
        {
            StartCoroutine(ShowMessage("Cần phải đủ 3 lá thẻ nhân vật cơ bản!"));
            return;
        }

        var deckNames = new List<string>();
        foreach (var card in _currentDeck)
            deckNames.Add(card.cardName);

        PlayerDataManager.Instance?.SaveDeck(_deckIndex, deckNames, deckNameInput.text);
        Debug.Log($"Đã lưu bộ bài: {deckNameInput.text}!");

        DeckSelectUI.Instance?.BackToSelect();
    }

    IEnumerator ShowMessage(string message)
    {
        if (deckInfoText != null)
        {
            string originalText = deckInfoText.text;
            deckInfoText.text = $"<color=#E74C3C>{message}</color>";
            yield return new WaitForSeconds(2.5f);
            deckInfoText.text = originalText;
        }
    }

    void OnBackToSelect()
    {
        DeckSelectUI.Instance?.BackToSelect();
    }
}