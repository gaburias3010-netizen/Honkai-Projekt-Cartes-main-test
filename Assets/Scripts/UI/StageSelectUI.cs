using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageSelectUI : MonoBehaviour
{
    [Header("UI")]
    public Transform stageContainer;
    public Button btnBack;
    public TMP_Text chapterNameText;

    [Header("Prefab")]
    public GameObject stageSlotPrefab;

    [Header("Deck Select")]
    public GameObject deckSelectPopup;
    public Transform deckSlotsContainer;
    public GameObject deckSlotPrefab;
    public Button btnCloseDeckSelect;

    private ChapterData _currentChapter;
    private StageData _selectedStage;

    void Start()
    {
        btnBack.onClick.AddListener(OnBack);
        btnCloseDeckSelect.onClick.AddListener(() => deckSelectPopup.SetActive(false));
        deckSelectPopup.SetActive(false);
    }

    public void LoadChapter(ChapterData chapter)
    {
        _currentChapter = chapter;
        if (chapterNameText != null)
            chapterNameText.text = chapter.chapterName;

        foreach (Transform child in stageContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < chapter.stages.Length; i++)
        {
            var stage = chapter.stages[i];
            var go = Instantiate(stageSlotPrefab, stageContainer);

            var nameText = go.transform.Find("StageNameText")?.GetComponent<TMP_Text>();
            var starText = go.transform.Find("StarText")?.GetComponent<TMP_Text>();
            var btn = go.GetComponent<Button>();

            if (nameText != null) nameText.text = stage.stageName;

            bool completed = PlayerDataManager.Instance.IsStageCompleted(
                                 chapter.chapterIndex, i);
            bool unlocked = PlayerDataManager.Instance.IsStageUnlocked(
                                 chapter.chapterIndex, i);

            if (starText != null)
                starText.text = completed ? "★" : (unlocked ? "☆" : "🔒");

            var image = go.GetComponent<Image>();
            if (image != null)
                image.color = unlocked ? Color.white : new Color(0.4f, 0.4f, 0.4f);

            if (btn != null)
            {
                btn.interactable = unlocked;
                var capturedStage = stage;
                var capturedIndex = i;
                btn.onClick.AddListener(() =>
                {
                    _selectedStage = capturedStage;
                    if (chapter.isTutorial)
                        StartStage(0); // Tutorial dùng deck 0
                    else
                        OpenDeckSelect();
                });
            }
        }
    }

    void OpenDeckSelect()
    {
        deckSelectPopup.SetActive(true);

        foreach (Transform child in deckSlotsContainer)
            Destroy(child.gameObject);

        int deckCount = 6;
        for (int i = 0; i < deckCount; i++)
        {
            var go = Instantiate(deckSlotPrefab, deckSlotsContainer);
            var nameText = go.transform.Find("DeckNameText")?.GetComponent<TMP_Text>();
            var btn = go.GetComponent<Button>();

            string name = PlayerDataManager.Instance?.GetDeckName(i) ?? $"Bộ Bài {i + 1}";
            if (nameText != null) nameText.text = name;

            int capturedIndex = i;
            if (btn != null)
                btn.onClick.AddListener(() => StartStage(capturedIndex));
        }
    }

    void StartStage(int deckIndex)
    {
        deckSelectPopup.SetActive(false);

        // Lưu stage và deck đã chọn
        PlayerDataManager.Instance.Data.selectedDeckIndex = deckIndex;
        PlayerDataManager.Instance.Save();

        StageLoader.selectedStage = _selectedStage;
        StageLoader.currentChapterIndex = _currentChapter.chapterIndex;
        StageLoader.currentStageIndex = System.Array.IndexOf(
            _currentChapter.stages, _selectedStage);

        SceneLoader.Instance?.LoadBattle();
    }

    void OnBack()
    {
        ChapterSelectUI chapterUI = FindFirstObjectByType<ChapterSelectUI>();
        chapterUI?.BackToChapter();
    }
}