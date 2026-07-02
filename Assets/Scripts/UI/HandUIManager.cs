using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HandUIManager : MonoBehaviour
{
    public static HandUIManager Instance { get; private set; }

    [Header("References")]
    public Transform handContent;
    public GameObject cardPrefab;
    public BattleManager battleManager;

    private List<GameObject> _cardObjects = new();

    void Awake()
    {
        Instance = this;
    }

    public void AddCardToHand(CardData card)
    {
        var go = Instantiate(cardPrefab, handContent);
        var display = go.GetComponent<CardDisplay>();
        display.Setup(new CardInstance(card));

        // Thêm drag handler
        var drag = go.GetComponent<CardDragHandler>();
        if (drag == null) drag = go.AddComponent<CardDragHandler>();
        drag.cardData = card;

        // Xóa listener cũ của button nếu có
        var btn = go.GetComponent<Button>();
        if (btn != null) btn.onClick.RemoveAllListeners();

        _cardObjects.Add(go);

        // Highlight nếu là lá tiến cấp
        RefreshUpgradeHighlight(go, card);
    }

    // Kiểm tra có thể tiến cấp không
    bool CanUpgrade(CardData upgradeCard)
    {
        if (upgradeCard.baseCharacter == null) return false;

        if (battleManager.player.currentSP < upgradeCard.upgradeSPCost)
            return false;

        var p = battleManager.player;
        bool hasBase = p.mainCharacter?.data == upgradeCard.baseCharacter ||
                       p.reserveLeft?.data == upgradeCard.baseCharacter ||
                       p.reserveRight?.data == upgradeCard.baseCharacter;

        return hasBase;
    }

    // Highlight lá tiến cấp — vàng nếu đủ điều kiện, xám nếu không
    void RefreshUpgradeHighlight(GameObject cardObj, CardData card)
    {
        if (card.cardType != CardType.CharacterUpgrade) return;

        var image = cardObj.GetComponent<Image>();
        if (image == null) return;

        if (CanUpgrade(card))
            image.color = new Color(1f, 0.85f, 0.2f); // vàng
        else
            image.color = new Color(0.5f, 0.5f, 0.5f); // xám
    }

    // Refresh highlight tất cả lá tiến cấp trên tay
    public void RefreshAllHighlights()
    {
        for (int i = 0; i < _cardObjects.Count; i++)
        {
            var display = _cardObjects[i].GetComponent<CardDisplay>();
            if (display != null &&
                display.Card.data.cardType == CardType.CharacterUpgrade)
            {
                RefreshUpgradeHighlight(_cardObjects[i], display.Card.data);
            }
        }
    }

    public void RemoveCardFromHand(GameObject cardObj)
    {
        _cardObjects.Remove(cardObj);
        Destroy(cardObj);
    }

    public void RemoveCardFromHandByData(CardData card)
    {
        for (int i = _cardObjects.Count - 1; i >= 0; i--)
        {
            var display = _cardObjects[i].GetComponent<CardDisplay>();
            if (display != null && display.Card.data == card)
            {
                Destroy(_cardObjects[i]);
                _cardObjects.RemoveAt(i);
                return;
            }
        }
    }

    public void ClearHand()
    {
        foreach (var go in _cardObjects)
            Destroy(go);
        _cardObjects.Clear();
    }
}