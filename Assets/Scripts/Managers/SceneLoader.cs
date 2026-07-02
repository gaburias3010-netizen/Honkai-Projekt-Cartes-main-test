using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadMainMenu() => SceneManager.LoadScene("MainMenu");
    public void LoadDeckBuilder() => SceneManager.LoadScene("DeckBuilder");
    public void LoadBattle() => SceneManager.LoadScene("Battle");
    public void LoadGacha() => SceneManager.LoadScene("Gacha");
    public void LoadChapterSelect() => SceneManager.LoadScene("ChapterSelect");

    public void ReloadCurrentScene()
    {
        string current = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(current);
    }
}