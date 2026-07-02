using System.Collections.Generic;
using UnityEngine;

public class EnemyHandUI : MonoBehaviour
{
    public static EnemyHandUI Instance { get; private set; }

    [Header("References")]
    public Transform handContent;
    public GameObject cardBackPrefab;
    public DeckManager enemyDeck;

    private List<GameObject> _cardObjects = new();

    void Awake()
    {
        Instance = this;
    }

    // Thêm 1 lá mặt sau vào tay địch
    public void AddCardBack()
    {
        var go = Instantiate(cardBackPrefab, handContent);

        // Chỉnh kích thước giống tay player
        var rect = go.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(75, 105);
        }

        _cardObjects.Add(go);
    }

    // Xóa 1 lá khỏi tay địch (khi địch dùng bài)
    public void RemoveCardBack()
    {
        if (_cardObjects.Count == 0) return;

        var last = _cardObjects[_cardObjects.Count - 1];
        _cardObjects.RemoveAt(_cardObjects.Count - 1);
        Destroy(last);
    }

    // Xóa toàn bộ tay địch
    public void ClearHand()
    {
        foreach (var go in _cardObjects)
            Destroy(go);
        _cardObjects.Clear();
    }

    // Refresh toàn bộ tay địch theo số lá thực tế
    public void RefreshHand(int cardCount)
    {
        ClearHand();
        for (int i = 0; i < cardCount; i++)
            AddCardBack();
    }
}