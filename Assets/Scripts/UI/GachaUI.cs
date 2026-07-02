using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public Button btnRoll;
    public Button btnBack;
    public TMP_Text coinsText;
    public TMP_Text resultText;
    public Image resultArtwork;
    public TMP_Text resultNameText;
    public GameObject resultPanel;

    [Header("References")]
    public CardData[] gachaPool; // Kéo 3 lá Herrscher vào đây

    private const int RollCost = 500;

    void Start()
    {
        btnRoll.onClick.AddListener(OnRoll);
        btnBack.onClick.AddListener(OnBack);
        resultPanel.SetActive(false);
        RefreshCoins();
    }

    void RefreshCoins()
    {
        int coins = PlayerDataManager.Instance?.Data.coins ?? 0;
        coinsText.text = $"Xu: {coins}";
    }

    void OnRoll()
    {
        var pm = PlayerDataManager.Instance;
        if (pm == null) return;

        // Kiểm tra đủ xu
        if (pm.Data.coins < RollCost)
        {
            resultPanel.SetActive(true);
            resultArtwork.gameObject.SetActive(false);
            resultNameText.text = "";
            resultText.text = "Không đủ xu!";
            resultText.color = new Color(1f, 0.2f, 0.2f);
            return;
        }

        // Tìm các lá chưa mở khoá trong pool
        var available = new List<CardData>();
        foreach (var card in gachaPool)
        {
            if (card != null && !pm.IsCardUnlocked(card.cardName))
                available.Add(card);
        }

        // Tất cả đã mở khoá
        if (available.Count == 0)
        {
            resultPanel.SetActive(true);
            resultArtwork.gameObject.SetActive(false);
            resultNameText.text = "";
            resultText.text = "Bạn đã có tất cả thẻ trong gói!";
            resultText.color = new Color(1f, 0.84f, 0f);
            return;
        }

        // Trừ xu
        pm.Data.coins -= RollCost;
        pm.Save();
        RefreshCoins();

        // Roll ngẫu nhiên
        var rolled = available[Random.Range(0, available.Count)];

        // Mở khoá thẻ
        pm.UnlockCard(rolled.cardName);
        pm.Save();

        // Hiện kết quả
        resultPanel.SetActive(true);
        resultText.text = "Chúc mừng!";
        resultText.color = new Color(1f, 0.84f, 0f);
        resultNameText.text = rolled.cardName;

        if (rolled.artwork != null)
        {
            resultArtwork.gameObject.SetActive(true);
            resultArtwork.sprite = rolled.artwork;
            resultArtwork.preserveAspect = true;
        }
        else
        {
            resultArtwork.gameObject.SetActive(false);
        }
    }

    void OnBack()
    {
        SceneLoader.Instance?.LoadMainMenu();
    }
}