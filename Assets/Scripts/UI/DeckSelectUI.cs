using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeckSelectUI : MonoBehaviour
{
    public static DeckSelectUI Instance { get; private set; }

    [Header("UI")]
    public GameObject deckSelectPanel;
    public GameObject deckEditPanel;
    public Transform deckSlotsContainer;
    public Button btnBack;

    [Header("Prefab")]
    public GameObject deckSlotPrefab;

    [Header("DeckEdit Reference")]
    public DeckEditUI deckEditUI;

    private const int MaxDecks = 6;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        btnBack.onClick.AddListener(OnBack);

        deckSelectPanel.SetActive(true);
        deckEditPanel.SetActive(false);

        RefreshDeckSlots();
    }

    public void RefreshDeckSlots()
    {
        foreach (Transform child in deckSlotsContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < MaxDecks; i++)
        {
            var go = Instantiate(deckSlotPrefab, deckSlotsContainer);
            var nameText = go.transform.Find("DeckNameText")?.GetComponent<TMP_Text>();
            var btnEdit = go.transform.Find("BtnEdit")?.GetComponent<Button>();
            var artwork = go.transform.Find("DeckArtwork")?.GetComponent<Image>();

            string deckName = PlayerDataManager.Instance?.GetDeckName(i) ?? $"Bộ Bài {i + 1}";
            if (nameText != null) nameText.text = deckName;

            // Hiện ảnh thẻ đầu tiên trong deck
            if (artwork != null)
            {
                var deck = PlayerDataManager.Instance?.GetDeck(i);
                if (deck != null && deck.Count > 0)
                {
                    // Tìm CardData từ tên
                    var firstCardName = deck[0];
                    var firstCard = deckEditUI.allCards != null
                        ? System.Array.Find(deckEditUI.allCards, c => c.cardName == firstCardName)
                        : null;

                    if (firstCard != null && firstCard.artwork != null)
                    {
                        artwork.sprite = firstCard.artwork;
                        artwork.color = Color.white;
                        artwork.preserveAspect = true;
                    }
                    else
                    {
                        artwork.sprite = null;
                        artwork.color = new Color(0.2f, 0.2f, 0.2f);
                    }
                }
                else
                {
                    artwork.sprite = null;
                    artwork.color = new Color(0.2f, 0.2f, 0.2f);
                }
            }

            int capturedIndex = i;
            if (btnEdit != null)
                btnEdit.onClick.AddListener(() => OpenDeckEdit(capturedIndex));
        }
    }

    void OpenDeckEdit(int deckIndex)
    {
        deckSelectPanel.SetActive(false);
        deckEditUI._deckIndex = deckIndex;
        deckEditPanel.SetActive(true);
        StartCoroutine(LoadDeckNextFrame(deckIndex));
    }

    IEnumerator LoadDeckNextFrame(int deckIndex)
    {
        yield return null;
        deckEditUI.LoadDeck(deckIndex);
    }

    public void BackToSelect()
    {
        deckSelectPanel.SetActive(true);
        deckEditPanel.SetActive(false);
        RefreshDeckSlots();
    }

    void OnBack()
    {
        SceneLoader.Instance?.LoadMainMenu();
    }
}