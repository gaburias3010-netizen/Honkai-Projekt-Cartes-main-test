using UnityEngine;
using TMPro;

public class DeckAreaUI : MonoBehaviour
{
    public static DeckAreaUI Instance { get; private set; }

    [Header("Player Deck")]
    public DeckManager playerDeck;
    public TMP_Text playerDeckCount;
    public TMP_Text playerDiscardCount;

    [Header("Enemy Deck")]
    public DeckManager enemyDeck;
    public TMP_Text enemyDeckCount;
    public TMP_Text enemyDiscardCount;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (playerDeck != null)
        {
            if (playerDeckCount != null)
                playerDeckCount.text = playerDeck.DeckCount.ToString();
            if (playerDiscardCount != null)
                playerDiscardCount.text = playerDeck.DiscardCount.ToString();
        }

        if (enemyDeck != null)
        {
            if (enemyDeckCount != null)
                enemyDeckCount.text = enemyDeck.DeckCount.ToString();
            if (enemyDiscardCount != null)
                enemyDiscardCount.text = enemyDeck.DiscardCount.ToString();
        }
    }
}