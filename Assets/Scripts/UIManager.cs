using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the main menu, HUD, pause menu and the extra buttons of the game over panel.
/// Score / best score / restart logic stays in GameManager.
/// </summary>
public class UIManager : MonoBehaviour
{
    // Survives a scene reload so "Restart" from the pause menu skips the main menu.
    private static bool skipMenuOnNextLoad;

    [Header("Panels")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Main Menu")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private RectTransform titleRect;

    [Header("Pause")]
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseRestartButton;
    [SerializeField] private Button pauseMenuButton;

    [Header("Game Over")]
    [SerializeField] private Button gameOverMenuButton;

    private Blade blade;
    private Spawner spawner;
    private bool inMenu;
    private bool isPaused;

    private void Awake()
    {
        blade = FindObjectOfType<Blade>();
        spawner = FindObjectOfType<Spawner>();
    }

    private void Start()
    {
        Bind(playButton, StartGame);
        Bind(quitButton, QuitGame);
        Bind(pauseButton, Pause);
        Bind(resumeButton, Resume);
        Bind(pauseRestartButton, RestartFromPause);
        Bind(pauseMenuButton, GoToMainMenu);
        Bind(gameOverMenuButton, GoToMainMenu);

        if (pausePanel != null) pausePanel.SetActive(false);

        if (skipMenuOnNextLoad)
        {
            skipMenuOnNextLoad = false;
            StartGame();
        }
        else
        {
            ShowMenu();
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }

        if (inMenu && titleRect != null)
        {
            float pulse = 1f + 0.03f * Mathf.Sin(Time.unscaledTime * 2.5f);
            titleRect.localScale = new Vector3(pulse, pulse, 1f);
        }

        if (pauseButton != null)
        {
            // Only show the pause button while the game is actually being played
            bool show = isPaused || CanPause();
            if (pauseButton.gameObject.activeSelf != show)
                pauseButton.gameObject.SetActive(show);
        }
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.AddListener(action);
    }

    private bool CanPause()
    {
        if (inMenu || isPaused) return false;
        if (blade == null || !blade.enabled) return false;
        if (gameOverPanel != null && gameOverPanel.activeSelf) return false;
        return true;
    }

    private void ShowMenu()
    {
        inMenu = true;
        isPaused = false;
        Time.timeScale = 1f;

        if (blade != null) blade.enabled = false;
        if (spawner != null) spawner.enabled = false;

        if (hud != null) hud.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void StartGame()
    {
        inMenu = false;
        isPaused = false;
        Time.timeScale = 1f;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (hud != null) hud.SetActive(true);

        if (blade != null) blade.enabled = true;
        if (spawner != null) spawner.enabled = true;
    }

    public void Pause()
    {
        if (!CanPause()) return;

        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void RestartFromPause()
    {
        skipMenuOnNextLoad = true;
        ReloadScene();
    }

    private void GoToMainMenu()
    {
        skipMenuOnNextLoad = false;
        ReloadScene();
    }

    private void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
