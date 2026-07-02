using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("References")]
    public BattleManager battleManager;

    [Header("SP")]
    public TMP_Text playerSPText;
    public TMP_Text enemySPText;

    [Header("Score")]
    public TMP_Text playerScoreText;
    public TMP_Text enemyScoreText;

    [Header("Buttons")]
    public Button btnEndTurn;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        btnEndTurn.onClick.AddListener(OnEndTurnClicked);
    }

    void OnEndTurnClicked()
    {
        if (battleManager.currentState != BattleManager.GameState.PlayerTurn)
            return;
        battleManager.EndPlayerTurn();
    }

    public void RefreshAll()
    {
        RefreshSP();
        RefreshScore();
        RefreshButtons();
    }

    public void RefreshSP()
    {
        if (battleManager.player == null) return;

        if (playerSPText != null)
            playerSPText.text =
                $"SP {battleManager.player.currentSP}/{PlayerState.MaxSP}";

        if (enemySPText != null)
            enemySPText.text =
                $"SP {battleManager.enemy.currentSP}/{PlayerState.MaxSP}";
    }

    public void RefreshScore()
    {
        if (battleManager.player == null) return;

        if (playerScoreText != null)
            playerScoreText.text =
                $"{battleManager.player.score}/{PlayerState.WinScore}";

        if (enemyScoreText != null)
            enemyScoreText.text =
                $"{battleManager.enemy.score}/{PlayerState.WinScore}";
    }

    public void RefreshButtons()
    {
        if (btnEndTurn == null) return;
        btnEndTurn.interactable =
            battleManager.currentState == BattleManager.GameState.PlayerTurn;
    }
}