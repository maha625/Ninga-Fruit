using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay")]
    [SerializeField] private Blade blade;
    [SerializeField] private Spawner spawner;

    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text hiscoreText;      // optionnel
    [SerializeField] private Image fadeImage;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private Button restartButton;

    public int score { get; private set; } = 0;
    private bool isGameOver = false;
    private bool restartRequested = false;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (restartButton != null)
            restartButton.onClick.RemoveListener(OnRestartClicked);
    }

    private void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);
        else
            Debug.LogError("GameManager : Restart Button n'est pas assign� !");

        NewGame();
    }

    private void OnRestartClicked()
    {
        Debug.Log("Restart cliqu�");
        restartRequested = true;
    }

    private void NewGame()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        restartRequested = false;

        if (FreezeEffect.Instance != null)
            FreezeEffect.Instance.ResetEffect();

        
ClearScene();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        blade.enabled = true;
        spawner.enabled = true;

        score = 0;
        scoreText.text = score.ToString();

        UpdateHiscoreText();
    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();

        foreach (Fruit fruit in fruits)
        {
            Destroy(fruit.gameObject);
        }

        Bomb[] bombs = FindObjectsOfType<Bomb>();

        foreach (Bomb bomb in bombs)
        {
            Destroy(bomb.gameObject);
        }
    }

    public void IncreaseScore(int points)
    {
        score += points;
        scoreText.text = score.ToString();

        float hiscore = PlayerPrefs.GetFloat("hiscore", 0);

        if (score > hiscore)
        {
            hiscore = score;
            PlayerPrefs.SetFloat("hiscore", hiscore);
        }

        UpdateHiscoreText();
    }

    private void UpdateHiscoreText()
    {
        if (hiscoreText != null)
            hiscoreText.text = "Best : " + (int)PlayerPrefs.GetFloat("hiscore", 0);
    }

    public void Explode()
    {
        if (isGameOver) return;
        isGameOver = true;

        blade.enabled = false;
        spawner.enabled = false;

        StartCoroutine(ExplodeSequence());
    }

    private IEnumerator ExplodeSequence()
    {
        float elapsed = 0f;
        float duration = 0.5f;

        // Fade to white
        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(Color.clear, Color.white, t);

            Time.timeScale = 1f - t;
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOver();

        
// Textes du Game Over
        int best = (int)PlayerPrefs.GetFloat("hiscore", 0);

        if (bestScoreText != null)
            bestScoreText.text = (score >= best && score > 0) ? "NEW BEST !" : "Best : " + best;

        if (finalScoreText != null)
            finalScoreText.text = "Score : 0";

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            yield return StartCoroutine(PopIn(gameOverPanel.transform));
        }

        if (finalScoreText != null)
            yield return StartCoroutine(CountUp(finalScoreText, score));

        // Attend le clic sur le bouton Restart
        restartRequested = false;
        yield return new WaitUntil(() => restartRequested);

        NewGame();

        elapsed = 0f;

        // Fade back in
        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(Color.white, Color.clear, t);

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }
    }

    private IEnumerator PopIn(Transform target)
    {
        float elapsed = 0f;
        float duration = 0.35f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float s = 1f + c3 * Mathf.Pow(t - 1f, 3) + c1 * Mathf.Pow(t - 1f, 2);

            target.localScale = Vector3.one * s;
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        target.localScale = Vector3.one;
    }

    private IEnumerator CountUp(TMP_Text label, int target, float duration = 0.8f)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            int value = Mathf.RoundToInt(Mathf.Lerp(0, target, t));
            label.text = "Score : " + value;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        label.text = "Score : " + target;
    }
}