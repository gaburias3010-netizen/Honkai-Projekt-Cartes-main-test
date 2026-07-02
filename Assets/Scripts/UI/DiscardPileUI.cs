using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DiscardPileUI : MonoBehaviour
{
    public static DiscardPileUI Instance { get; private set; }

    [Header("References")]
    public DeckManager playerDeck;
    public DeckManager enemyDeck;
    public GameObject cardPrefab;

    [Header("Player Discard Pile")]
    public Image playerDiscardImage;
    public TMP_Text playerDiscardCount;
    public Button playerDiscardBtn;

    [Header("Enemy Discard Pile")]
    public Image enemyDiscardImage;
    public TMP_Text enemyDiscardCount;
    public Button enemyDiscardBtn;

    [Header("Discard View Panel")]
    public GameObject discardViewPanel;
    public Transform discardViewContent;
    public Button btnCloseDiscard;
    public TMP_Text discardViewTitle;

    private List<GameObject> _cardObjects = new();

    void Awake()
    {
        Instance = this;
        discardViewPanel.SetActive(false);
    }

    void Start()
    {
        playerDiscardBtn.onClick.AddListener(OnPlayerDiscardClicked);
        enemyDiscardBtn.onClick.AddListener(OnEnemyDiscardClicked);
        btnCloseDiscard.onClick.AddListener(CloseDiscardView);
        Refresh();
    }

    public void Refresh()
    {
        RefreshPlayer();
        RefreshEnemy();
    }

    public void RefreshPlayer()
    {
        if (playerDeck == null) return;

        var discard = playerDeck.DiscardPile;

        if (playerDiscardCount != null)
            playerDiscardCount.text = discard.Count.ToString();

        if (playerDiscardImage != null)
        {
            if (discard.Count > 0)
            {
                var lastCard = discard[discard.Count - 1];
                if (lastCard.artwork != null)
                {
                    playerDiscardImage.sprite = lastCard.artwork;
                    playerDiscardImage.color = Color.white;
                }
                else
                {
                    playerDiscardImage.sprite = null;
                    playerDiscardImage.color = new Color(0.3f, 0.3f, 0.3f);
                }
            }
            else
            {
                playerDiscardImage.sprite = null;
                playerDiscardImage.color = new Color(0.2f, 0.2f, 0.2f);
            }
        }
    }

    public void RefreshEnemy()
    {
        if (enemyDeck == null) return;

        var discard = enemyDeck.DiscardPile;

        if (enemyDiscardCount != null)
            enemyDiscardCount.text = discard.Count.ToString();

        if (enemyDiscardImage != null)
        {
            if (discard.Count > 0)
            {
                var lastCard = discard[discard.Count - 1];
                if (lastCard.artwork != null)
                {
                    enemyDiscardImage.sprite = lastCard.artwork;
                    enemyDiscardImage.color = Color.white;
                }
                else
                {
                    enemyDiscardImage.sprite = null;
                    enemyDiscardImage.color = new Color(0.3f, 0.3f, 0.3f);
                }
            }
            else
            {
                enemyDiscardImage.sprite = null;
                enemyDiscardImage.color = new Color(0.2f, 0.2f, 0.2f);
            }
        }
    }

    void OnPlayerDiscardClicked()
    {
        ShowDiscardView(playerDeck.DiscardPile, "Bài bỏ - Player");
    }

    void OnEnemyDiscardClicked()
    {
        ShowDiscardView(enemyDeck.DiscardPile, "Bài bỏ - Địch");
    }

    void ShowDiscardView(List<CardData> cards, string title)
    {
        discardViewPanel.SetActive(true);
        discardViewTitle.text = $"{title} ({cards.Count} lá)";

        foreach (var go in _cardObjects)
            Destroy(go);
        _cardObjects.Clear();

        foreach (var card in cards)
        {
            var go = Instantiate(cardPrefab, discardViewContent);
            var display = go.GetComponent<CardDisplay>();
            if (display != null)
                display.Setup(new CardInstance(card));
            _cardObjects.Add(go);
        }
    }

    void CloseDiscardView()
    {
        discardViewPanel.SetActive(false);

        foreach (var go in _cardObjects)
            Destroy(go);
        _cardObjects.Clear();
    }
}