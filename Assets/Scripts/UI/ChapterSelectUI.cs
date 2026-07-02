using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChapterSelectUI : MonoBehaviour
{
    [Header("UI")]
    public Transform chapterContainer;
    public Button btnBack;

    [Header("Prefab")]
    public GameObject chapterSlotPrefab;

    [Header("Data")]
    public ChapterData[] allChapters;

    [Header("References")]
    public StageSelectUI stageSelectUI;
    public GameObject chapterPanel;
    public GameObject stagePanel;

    void Start()
    {
        btnBack.onClick.AddListener(OnBack);
        chapterPanel.SetActive(true);
        stagePanel.SetActive(false);
        RefreshChapters();
    }

    void RefreshChapters()
    {
        foreach (Transform child in chapterContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < allChapters.Length; i++)
        {
            var chapter = allChapters[i];
            var go = Instantiate(chapterSlotPrefab, chapterContainer);

            var nameText = go.transform.Find("ChapterNameText")?.GetComponent<TMP_Text>();
            var thumbnail = go.transform.Find("Thumbnail")?.GetComponent<Image>();
            var lockIcon = go.transform.Find("LockIcon")?.GetComponent<GameObject>();
            var btn = go.GetComponent<Button>();

            if (nameText != null) nameText.text = chapter.chapterName;
            if (thumbnail != null && chapter.thumbnail != null)
                thumbnail.sprite = chapter.thumbnail;

            bool unlocked = i == 0 || PlayerDataManager.Instance.IsChapterCompleted(i - 1);

            if (lockIcon != null) lockIcon.SetActive(!unlocked);
            if (btn != null)
            {
                btn.interactable = unlocked;
                var capturedChapter = chapter;
                btn.onClick.AddListener(() => OpenChapter(capturedChapter));
            }
        }
    }

    void OpenChapter(ChapterData chapter)
    {
        chapterPanel.SetActive(false);
        stagePanel.SetActive(true);
        stageSelectUI.LoadChapter(chapter);
    }

    void OnBack()
    {
        SceneLoader.Instance?.LoadMainMenu();
    }

    public void BackToChapter()
    {
        chapterPanel.SetActive(true);
        stagePanel.SetActive(false);
        RefreshChapters();
    }
}