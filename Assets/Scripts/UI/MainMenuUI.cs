using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text coinsText;
    public Button btnPlay;
    public Button btnDeckBuilder;
    public Button btnGacha;

    void Start()
    {
        RefreshCoins();
        btnPlay.onClick.AddListener(OnPlay);
        btnDeckBuilder.onClick.AddListener(OnDeckBuilder);
        btnGacha.onClick.AddListener(OnGacha);
    }

    void RefreshCoins()
    {
        int coins = PlayerDataManager.Instance?.Data.coins ?? 0;
        coinsText.text = $"{coins} xu";
    }

    void OnPlay()
    {
        SceneLoader.Instance?.LoadBattle();
    }

    void OnDeckBuilder()
    {
        SceneLoader.Instance?.LoadDeckBuilder();
    }

    void OnGacha()
    {
        SceneLoader.Instance?.LoadGacha();
    }
}