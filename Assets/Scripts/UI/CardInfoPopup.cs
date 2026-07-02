using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardInfoPopup : MonoBehaviour
{
    public static CardInfoPopup Instance { get; private set; }

    [Header("Popup Panel")]
    public GameObject panel;

    [Header("Left — Card Image")]
    public TMP_Text cardNameText;
    public Image cardArtwork;
    public TMP_Text cardTypeText;

    [Header("Right — Stats")]
    public GameObject statsSection;
    public TMP_Text atkText;
    public TMP_Text hpText;
    public TMP_Text spCostText;
    public GameObject spCostRow;

    [Header("Right — Description")]
    public TMP_Text descriptionText;
    public TMP_Text qteText;
    public TMP_Text ultimateText;
    public GameObject qteSection;
    public GameObject ultimateSection;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(CardData card)
    {
        panel.SetActive(true);

        // Tên và artwork
        cardNameText.text = card.cardName;
        cardArtwork.sprite = card.artwork;
        cardArtwork.color = card.artwork != null ? Color.white : new Color(0.2f, 0.2f, 0.2f);

        // Loại thẻ
        cardTypeText.text = card.cardType switch
        {
            CardType.Character => "Thẻ Nhân Vật Cơ Bản",
            CardType.CharacterUpgrade => "Thẻ Nhân Vật Tiến Cấp",
            CardType.Spell => "Thẻ Phép",
            CardType.Attack => "Thẻ Tấn Công Cơ Bản",
            CardType.Dodge => "Thẻ Né Cơ Bản",
            _ => ""
        };

        // Stats ATK/HP
        bool isCharacter = card.cardType == CardType.Character ||
                           card.cardType == CardType.CharacterUpgrade;
        statsSection.SetActive(isCharacter);

        if (isCharacter)
        {
            atkText.text = card.attack.ToString();
            hpText.text = card.maxHP.ToString();

            bool isUpgrade = card.cardType == CardType.CharacterUpgrade;
            spCostRow.SetActive(isUpgrade);
            if (isUpgrade)
                spCostText.text = card.upgradeSPCost.ToString();
        }

        // Description chính
        if (descriptionText != null)
            descriptionText.text = card.description;

        // QTE
        bool hasQTE = isCharacter && card.hasQTE;
        if (qteSection != null) qteSection.SetActive(hasQTE);
        if (hasQTE && qteText != null)
        {
            if (!string.IsNullOrEmpty(card.qteDescription))
            {
                qteText.text = $"[QTE] {card.qteDescription}";
            }
            else
            {
                string conditionText = card.qteCondition switch
                {
                    QTECondition.AllyAttacked => "sau khi đồng đội Tấn Công",
                    QTECondition.AllyUsedSkill => "sau khi đồng đội dùng Skill Tất Sát",
                    QTECondition.EnemyAttacked => "khi địch tấn công",
                    QTECondition.AllyHPBelow50 => "khi HP đồng đội dưới 50%",
                    _ => ""
                };

                string effectText = card.qteEffect switch
                {
                    QTEEffect.GainSP => $"Hồi {card.qteValue} SP",
                    QTEEffect.DealDamage => $"Gây {card.qteValue} sát thương",
                    QTEEffect.DealDamageAll => $"Gây {card.qteValue} sát thương toàn bộ địch",
                    QTEEffect.HealAlly => $"Hồi {card.qteValue} HP",
                    QTEEffect.DrawCard => $"Rút {card.qteValue} lá bài",
                    QTEEffect.BuffAttack => $"Tăng ATK +{card.qteValue}",
                    _ => ""
                };

                string limitNote = card.qteLimitOnce ? " (1 lần/lượt)" : "";
                qteText.text = $"[QTE] Có thể sử dụng {conditionText}\n{effectText}{limitNote}";
            }
        }

        // Ultimate
        bool hasUltimate = isCharacter && card.hasUltimate;
        if (ultimateSection != null) ultimateSection.SetActive(hasUltimate);
        if (hasUltimate && ultimateText != null)
        {
            if (!string.IsNullOrEmpty(card.ultimateDescription))
                ultimateText.text = $"[Skill Tất Sát] Tiêu hao SP: {card.ultimateSPCost}\n{card.ultimateDescription}";
            else
                ultimateText.text = $"[Skill Tất Sát] Tiêu hao SP: {card.ultimateSPCost}";
        }
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}