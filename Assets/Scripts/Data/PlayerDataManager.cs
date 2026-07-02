using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class DeckData
{
    public string name = "Bộ Bài";
    public List<string> cards = new List<string>();
}

[Serializable]
public class PlayerData
{
    public int coins = 500;
    public List<string> unlockedCards = new List<string>();
    public List<DeckData> decks = new List<DeckData>();
    public List<string> completedStages = new List<string>();
    public int selectedDeckIndex = 0;
}

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    public PlayerData Data { get; private set; }

    [Header("Tất cả CardData trong game")]
    public CardData[] allCards;

    private string _savePath;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _savePath = Path.Combine(Application.persistentDataPath, "playerdata.json");
        Load();
    }

    // ==================== SAVE / LOAD ====================

    public void Save()
    {
        string json = JsonUtility.ToJson(Data, prettyPrint: true);
        File.WriteAllText(_savePath, json);
        Debug.Log($"Đã lưu dữ liệu: {_savePath}");
    }

    public void Load()
    {
        if (File.Exists(_savePath))
        {
            string json = File.ReadAllText(_savePath);
            Data = JsonUtility.FromJson<PlayerData>(json);
            if (Data.completedStages == null)
                Data.completedStages = new List<string>();
            Debug.Log($"Đã tải dữ liệu — Xu: {Data.coins}");
        }
        else
        {
            Data = new PlayerData();
            SetupDefaultUnlockedCards();
            SetupDefaultDecks();
            Save();
            Debug.Log("Tạo dữ liệu mới!");
        }
    }

    void SetupDefaultUnlockedCards()
    {
        Data.unlockedCards = new List<string>();

        if (allCards == null || allCards.Length == 0)
        {
            Debug.LogWarning("allCards chưa được kéo vào PlayerDataManager!");
            return;
        }

        foreach (var card in allCards)
        {
            if (card == null) continue;
            if (card.cardType != CardType.CharacterUpgrade)
                Data.unlockedCards.Add(card.cardName);
        }

        Debug.Log($"Mở khoá sẵn {Data.unlockedCards.Count} thẻ!");
    }

    void SetupDefaultDecks()
    {
        Data.decks = new List<DeckData>();

        var defaultDeck = new DeckData { name = "Bộ Bài 1", cards = new List<string>() };
        defaultDeck.cards.Add("Kiana Kaslana");
        defaultDeck.cards.Add("Bronya Zaychik");
        defaultDeck.cards.Add("Raiden Mei");
        for (int i = 0; i < 15; i++) defaultDeck.cards.Add("Tấn công thường");
        for (int i = 0; i < 8; i++) defaultDeck.cards.Add("Né");
        Data.decks.Add(defaultDeck);

        for (int i = 1; i < 6; i++)
            Data.decks.Add(new DeckData
            {
                name = $"Bộ Bài {i + 1}",
                cards = new List<string>()
            });
    }

    // ==================== COINS ====================

    public bool SpendCoins(int amount)
    {
        if (Data.coins < amount) { Debug.Log("Không đủ xu!"); return false; }
        Data.coins -= amount;
        Save();
        return true;
    }

    public void AddCoins(int amount)
    {
        Data.coins += amount;
        Save();
        Debug.Log($"Nhận {amount} xu! Tổng: {Data.coins}");
    }

    // ==================== CARDS ====================

    public bool IsCardUnlocked(string cardName)
    {
        return Data.unlockedCards.Contains(cardName);
    }

    public void UnlockCard(string cardName)
    {
        if (!Data.unlockedCards.Contains(cardName))
        {
            Data.unlockedCards.Add(cardName);
            Save();
            Debug.Log($"Mở khoá thẻ: {cardName}!");
        }
    }

    // ==================== DECK ====================

    public void SaveDeck(int index, List<string> cardNames, string deckName)
    {
        while (Data.decks.Count <= index)
            Data.decks.Add(new DeckData
            {
                name = $"Bộ Bài {Data.decks.Count + 1}",
                cards = new List<string>()
            });

        Data.decks[index].cards = new List<string>(cardNames);
        Data.decks[index].name = deckName;
        Save();
        Debug.Log($"Đã lưu bộ bài [{index}]: {deckName} ({cardNames.Count} lá)");
    }

    public void SaveDeck(List<string> cardNames)
    {
        SaveDeck(0, cardNames, GetDeckName(0));
    }

    public List<string> GetDeck(int index)
    {
        if (index >= 0 && index < Data.decks.Count)
            return new List<string>(Data.decks[index].cards);
        return new List<string>();
    }

    public string GetDeckName(int index)
    {
        if (index >= 0 && index < Data.decks.Count)
            return Data.decks[index].name;
        return $"Bộ Bài {index + 1}";
    }

    public List<string> GetCurrentDeck()
    {
        return GetDeck(0);
    }

    public void SetActiveDeck(int index)
    {
        if (index < 0 || index >= Data.decks.Count) return;
        var selected = Data.decks[index];
        Data.decks.RemoveAt(index);
        Data.decks.Insert(0, selected);
        Save();
        Debug.Log($"Đã chọn bộ bài: {selected.name}");
    }

    // ==================== STAGE PROGRESS ====================

    public bool IsStageCompleted(int chapter, int stage)
    {
        return Data.completedStages.Contains($"{chapter}_{stage}");
    }

    public void CompleteStage(int chapter, int stage)
    {
        string key = $"{chapter}_{stage}";
        if (!Data.completedStages.Contains(key))
        {
            Data.completedStages.Add(key);
            Save();
            Debug.Log($"Hoàn thành màn {chapter}-{stage}!");
        }
    }

    public bool IsStageUnlocked(int chapter, int stage)
    {
        if (chapter == 0 && stage == 0) return true;
        if (stage == 0)
            return IsChapterCompleted(chapter - 1);
        else
            return IsStageCompleted(chapter, stage - 1);
    }

    public bool IsChapterCompleted(int chapter)
    {
        return Data.completedStages.Contains($"chapter_{chapter}_done");
    }

    public void CompleteChapter(int chapter)
    {
        string key = $"chapter_{chapter}_done";
        if (!Data.completedStages.Contains(key))
        {
            Data.completedStages.Add(key);
            Save();
        }
    }

    // ==================== RESET ====================

    public void ResetData()
    {
        Data = new PlayerData();
        SetupDefaultUnlockedCards();
        SetupDefaultDecks();
        Save();
        Debug.Log("Đã reset dữ liệu!");
    }

    // ==================== DEBUG ====================

    public void PrintData()
    {
        Debug.Log($"=== PLAYER DATA ===");
        Debug.Log($"Xu: {Data.coins}");
        Debug.Log($"Thẻ đã mở: {string.Join(", ", Data.unlockedCards)}");
        for (int i = 0; i < Data.decks.Count; i++)
            Debug.Log($"Deck [{i}] {Data.decks[i].name}: {Data.decks[i].cards.Count} lá");
    }
}