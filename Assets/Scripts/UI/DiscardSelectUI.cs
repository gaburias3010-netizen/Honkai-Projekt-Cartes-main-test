using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiscardSelectUI : MonoBehaviour
{
    public static DiscardSelectUI Instance { get; private set; }

    [Header("UI")]
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text infoText;
    public Transform cardContainer;
    public Button btnConfirm;
    public Button btnCancel;

    [Header("References")]
    public GameObject cardPrefab;

    private List<GameObject> _cardObjects = new();
    private List<bool> _selectedFlags = new(); // track chọn theo index
    private List<CardData> _handCards = new();

    private int _minDiscard;
    private int _maxDiscard;

    private Action<List<CardData>> _onConfirm;
    private Action _onCancel;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    void Start()
    {
        btnConfirm.onClick.AddListener(OnConfirm);
        btnCancel.onClick.AddListener(OnCancel);
    }

    public void Show(
        List<CardData> handCards,
        string title,
        int minDiscard,
        int maxDiscard,
        Action<List<CardData>> onConfirm,
        Action onCancel = null)
    {
        panel.SetActive(true);

        _handCards = new List<CardData>(handCards);
        _minDiscard = minDiscard;
        _maxDiscard = maxDiscard == 0 ? handCards.Count : maxDiscard;
        _onConfirm = onConfirm;
        _onCancel = onCancel;

        // Reset flags
        _selectedFlags.Clear();
        for (int i = 0; i < handCards.Count; i++)
            _selectedFlags.Add(false);

        titleText.text = title;
        UpdateInfo();

        // Tạo thẻ hiển thị
        foreach (var go in _cardObjects) Destroy(go);
        _cardObjects.Clear();

        for (int i = 0; i < handCards.Count; i++)
        {
            var go = Instantiate(cardPrefab, cardContainer);
            var display = go.GetComponent<CardDisplay>();
            display.Setup(new CardInstance(handCards[i]));

            var rect = go.GetComponent<RectTransform>();
            if (rect != null) rect.sizeDelta = new Vector2(90, 130);

            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();

            int capturedIndex = i; // capture index thay vì CardData
            btn.onClick.AddListener(() => ToggleCard(capturedIndex));

            _cardObjects.Add(go);
        }

        RefreshConfirmButton();
    }

    void ToggleCard(int index)
    {
        if (index < 0 || index >= _selectedFlags.Count) return;

        var image = _cardObjects[index].GetComponent<Image>();

        if (_selectedFlags[index])
        {
            // Bỏ chọn
            _selectedFlags[index] = false;
            if (image != null) image.color = Color.white;
        }
        else
        {
            // Kiểm tra giới hạn tối đa
            int currentSelected = _selectedFlags.Count(f => f);
            if (currentSelected >= _maxDiscard)
            {
                Debug.Log($"Chỉ được bỏ tối đa {_maxDiscard} lá!");
                return;
            }
            _selectedFlags[index] = true;
            if (image != null) image.color = new Color(1f, 0.5f, 0.2f); // cam
        }

        UpdateInfo();
        RefreshConfirmButton();
    }

    void UpdateInfo()
    {
        int selected = _selectedFlags.Count(f => f);
        string maxText = _maxDiscard >= _handCards.Count ? "không giới hạn" : $"tối đa {_maxDiscard}";
        infoText.text = $"Đã chọn: {selected} lá ({maxText})";
    }

    void RefreshConfirmButton()
    {
        int selected = _selectedFlags.Count(f => f);
        btnConfirm.interactable = selected >= _minDiscard;
    }

    void OnConfirm()
    {
        panel.SetActive(false);

        // Lấy danh sách CardData theo index đã chọn
        var confirmed = new List<CardData>();
        for (int i = 0; i < _selectedFlags.Count; i++)
        {
            if (_selectedFlags[i])
                confirmed.Add(_handCards[i]);
        }

        _selectedFlags.Clear();
        foreach (var go in _cardObjects) Destroy(go);
        _cardObjects.Clear();

        _onConfirm?.Invoke(confirmed);
    }

    void OnCancel()
    {
        panel.SetActive(false);

        _selectedFlags.Clear();
        foreach (var go in _cardObjects) Destroy(go);
        _cardObjects.Clear();

        _onCancel?.Invoke();
    }
}