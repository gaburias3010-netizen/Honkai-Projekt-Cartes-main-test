using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    [Header("UI")]
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text scoreText;
    public Button btnReplay;
    public Button btnMainMenu;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        panel.SetActive(false);
        btnReplay.onClick.AddListener(OnReplay);
        btnMainMenu.onClick.AddListener(OnMainMenu);
    }

    public void ShowVictory(int playerScore, int enemyScore)
    {
        panel.SetActive(true);
        titleText.text = "THẮNG RỒI!";
        titleText.color = new Color(1f, 0.84f, 0f);
        scoreText.text = $"Tỉ số: {playerScore} - {enemyScore}";

        // Cộng 500 xu khi thắng
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.Data.coins += 500;
            PlayerDataManager.Instance.Save();
        }
    }

    public void ShowDefeat(int playerScore, int enemyScore)
    {
        panel.SetActive(true);
        titleText.text = "THUA RỒI!";
        titleText.color = new Color(1f, 0.2f, 0.2f);
        scoreText.text = $"Tỉ số: {playerScore} - {enemyScore}";
    }

    void OnReplay()
    {
        SceneLoader.Instance?.LoadBattle();
    }

    void OnMainMenu()
    {
        SceneLoader.Instance?.LoadMainMenu();
    }
}