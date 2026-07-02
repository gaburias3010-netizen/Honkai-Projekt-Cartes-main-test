using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardDisplay : MonoBehaviour
{
    [Header("UI References")]
    public Image artwork;
    public TMP_Text cardNameText;
    public TMP_Text hpText;
    public TMP_Text attackText;
    public GameObject attackBadge;
    public GameObject hpBadge;

    private CardInstance _card;
    public CardInstance Card => _card;

    public void Setup(CardInstance card)
    {
        _card = card;

        if (card.data.artwork != null)
            artwork.sprite = card.data.artwork;

        if (cardNameText != null)
            cardNameText.gameObject.SetActive(false);

        // Chỉ hiện ATK/HP nếu đang trong trận (BattleManager tồn tại)
        // và là thẻ nhân vật cơ bản
        bool isInBattle = BattleManager.Instance != null;
        bool isBaseCharacter = card.data.cardType == CardType.Character && isInBattle;

        if (attackBadge != null) attackBadge.SetActive(isBaseCharacter);
        if (hpBadge != null) hpBadge.SetActive(isBaseCharacter);

        if (isBaseCharacter)
        {
            if (attackText != null) attackText.text = card.data.attack.ToString();
            if (hpText != null) hpText.text = card.currentHP.ToString();
        }
    }

    public void UpdateHP()
    {
        if (_card == null) return;
        if (hpText != null)
            hpText.text = $"{_card.currentHP}/{_card.data.maxHP}";
    }
}