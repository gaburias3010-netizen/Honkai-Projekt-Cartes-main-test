using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class DodgePopupUI : MonoBehaviour
{
    public static DodgePopupUI Instance { get; private set; }

    [Header("References")]
    public BattleManager battleManager;
    public HandUIManager handUIManager;

    [Header("UI")]
    public GameObject popup;
    public TMP_Text titleText;
    public TMP_Text damageText;
    public Button btnDodge;
    public Button btnSkipDodge;

    void Awake()
    {
        Instance = this;
        popup.SetActive(false);
    }

    void Start()
    {
        btnDodge.onClick.AddListener(OnDodgeClicked);
        btnSkipDodge.onClick.AddListener(OnSkipClicked);
    }

    // Gọi khi địch tấn công — hiện popup
    public void ShowDodgePopup(int incomingDamage, List<CardData> dodgeCardsInHand)
    {
        popup.SetActive(true);

        titleText.text = "Địch đang tấn công!";
        damageText.text = $"Sát thương: {incomingDamage}";

        // Chỉ cho bấm Né nếu có lá né trong tay
        bool hasDodge = dodgeCardsInHand != null && dodgeCardsInHand.Count > 0;
        btnDodge.interactable = hasDodge;

        if (!hasDodge)
        {
            var txt = btnDodge.GetComponentInChildren<TMP_Text>();
            if (txt != null) txt.text = "Né (không có bài)";
        }
        else
        {
            var txt = btnDodge.GetComponentInChildren<TMP_Text>();
            if (txt != null) txt.text = "Né";
        }
    }

    public void HidePopup()
    {
        popup.SetActive(false);
    }

    void OnDodgeClicked()
    {
        // Tìm lá né đầu tiên trong tay
        var dodgeCard = battleManager.playerDeck.Hand
            .Find(c => c.cardType == CardType.Dodge);

        if (dodgeCard == null) return;

        HidePopup();

        // Xóa lá né khỏi UI tay bài
        handUIManager.RemoveCardFromHandByData(dodgeCard);

        battleManager.PlayerUseDodge(dodgeCard);
    }

    void OnSkipClicked()
    {
        HidePopup();
        battleManager.PlayerSkipDodge();
    }
}