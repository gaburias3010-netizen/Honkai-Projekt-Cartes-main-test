using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSlotUI : MonoBehaviour
{
    [Header("UI References")]
    public Image charArtwork;
    public TMP_Text hpBadgeText;
    public TMP_Text atkText;
    public GameObject attackBadge;
    public GameObject hpBadge;
    public GameObject emptyIndicator;

    [Header("QTE")]
    public GameObject btnQTE;

    [Header("Ultimate")]
    public GameObject ultimateBtn;
    public TMP_Text ultimateSPText;

    private CharacterInstance _character;

    public void Setup(CharacterInstance character)
    {
        _character = character;
        gameObject.SetActive(true);

        if (emptyIndicator != null)
            emptyIndicator.SetActive(false);

        if (character.data.artwork != null)
        {
            charArtwork.enabled = true;
            charArtwork.sprite = character.data.artwork;
            charArtwork.color = Color.white;
            charArtwork.preserveAspect = true;
        }
        else
        {
            charArtwork.enabled = false;
        }

        if (attackBadge != null) attackBadge.SetActive(true);
        if (hpBadge != null) hpBadge.SetActive(true);
        if (btnQTE != null) btnQTE.SetActive(false);

        // Gắn sự kiện QTE
        if (btnQTE != null)
        {
            var btn = btnQTE.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                var capturedChar = character;
                btn.onClick.AddListener(() =>
                    BattleManager.Instance.PlayerUseQTE(capturedChar));
            }
        }

        // Setup Ultimate button
        SetupUltimateButton(character);

        UpdateStats();
    }

    void SetupUltimateButton(CharacterInstance character)
    {
        if (ultimateBtn == null) return;

        // Chỉ hiện nếu có Ultimate và đang ở slot Main
        bool isMain = character.position == SlotPosition.Main;
        bool hasUlt = character.data.hasUltimate;

        ultimateBtn.SetActive(isMain && hasUlt);

        if (isMain && hasUlt)
        {
            // Hiện số SP cần
            if (ultimateSPText != null)
                ultimateSPText.text = character.data.ultimateSPCost.ToString();

            // Gắn sự kiện bấm
            var btn = ultimateBtn.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                    BattleManager.Instance.PlayerUseUltimate());
            }

            // Cập nhật màu sắc theo SP
            RefreshUltimateButton();
        }
    }

    public void RefreshUltimateButton()
    {
        if (ultimateBtn == null || _character == null) return;
        if (!_character.data.hasUltimate) return;
        if (_character.position != SlotPosition.Main) return;

        var image = ultimateBtn.GetComponent<Image>();
        if (image == null) return;

        int currentSP = BattleManager.Instance.player.currentSP;
        int requiredSP = _character.data.ultimateSPCost;

        if (currentSP >= requiredSP)
        {
            // Đủ SP — phát sáng vàng
            image.color = new Color(1f, 0.85f, 0f);
            ultimateBtn.GetComponent<Button>().interactable = true;
        }
        else
        {
            // Chưa đủ SP — tối
            image.color = new Color(0.2f, 0.2f, 0.2f);
            ultimateBtn.GetComponent<Button>().interactable = false;
        }
    }

    public void SetEmpty()
    {
        _character = null;

        if (emptyIndicator != null) emptyIndicator.SetActive(true);

        if (charArtwork != null)
        {
            charArtwork.sprite = null;
            charArtwork.enabled = false;
        }

        if (attackBadge != null) attackBadge.SetActive(false);
        if (hpBadge != null) hpBadge.SetActive(false);
        if (btnQTE != null) btnQTE.SetActive(false);
        if (ultimateBtn != null) ultimateBtn.SetActive(false);

        if (hpBadgeText != null) hpBadgeText.text = "";
        if (atkText != null) atkText.text = "";
    }

    public void UpdateStats()
    {
        if (_character == null) return;

        if (atkText != null)
            atkText.text = _character.CurrentAttack.ToString();
        if (hpBadgeText != null)
            hpBadgeText.text = _character.currentHP.ToString();
    }

    public void RefreshQTEButton()
    {
        if (btnQTE == null || _character == null) return;
        btnQTE.SetActive(_character.isQTEReady);
    }

    public void UpdateHP() => UpdateStats();

    public CharacterInstance Character => _character;
}