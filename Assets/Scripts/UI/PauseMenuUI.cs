using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;
    public Button btnPause;
    public Button btnResume;
    public Button btnMainMenu;

    void Start()
    {
        pausePanel.SetActive(false);
        btnPause.onClick.AddListener(OnPause);
        btnResume.onClick.AddListener(OnResume);
        btnMainMenu.onClick.AddListener(OnMainMenu);
    }

    void OnPause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void OnResume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void OnMainMenu()
    {
        Time.timeScale = 1f;
        SceneLoader.Instance?.LoadMainMenu();
    }
}