using UnityEngine;

/// <summary>
/// Global "fruit slow motion" state. Does NOT touch Time.timeScale, so pause,
/// game over and the UIManager keep working exactly as before.
/// Fruits read FreezeEffect.Scale (1 = normal speed, 0.3 = 30% speed).
/// </summary>
public class FreezeEffect : MonoBehaviour
{
    public static FreezeEffect Instance { get; private set; }

    /// <summary>Current speed multiplier applied to fruits (1 = normal).</summary>
    public static float Scale => Instance != null ? Instance.currentScale : 1f;

    /// <summary>True while a freeze is running.</summary>
    public static bool IsActive => Instance != null && Instance.remaining > 0f;

    [Header("Defaults (a FrozenFruit can override them)")]
    [Range(0.05f, 1f)] [SerializeField] private float slowScale = 0.3f;
    [SerializeField] private float easeTime = 0.35f;

    [Header("Optional screen tint")]
    [Tooltip("Full-screen icy overlay. Fades in while the freeze is active.")]
    [SerializeField] private CanvasGroup overlay;
    [Range(0f, 1f)] [SerializeField] private float overlayMaxAlpha = 1f;


    private float currentScale = 1f;
    private float remaining = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

private void Update()
    {
        // Time.deltaTime is 0 while the game is paused, so the timer pauses too.
        if (remaining > 0f)
            remaining -= Time.deltaTime;

        float target = remaining > 0f ? slowScale : 1f;
        float step = Time.deltaTime * (1f - slowScale) / Mathf.Max(0.01f, easeTime);
        currentScale = Mathf.MoveTowards(currentScale, target, step);

        UpdateOverlay();
    }

    private void UpdateOverlay()
    {
        if (overlay == null) return;

        // 0 at normal speed, 1 at full freeze.
        float strength = slowScale < 1f ? Mathf.Clamp01((1f - currentScale) / (1f - slowScale)) : 0f;
        overlay.alpha = strength * overlayMaxAlpha;
    }

    public void Activate(float duration, float scale)
    {
        slowScale = Mathf.Clamp(scale, 0.05f, 1f);
        remaining = Mathf.Max(remaining, duration);
    }

public void ResetEffect()
    {
        remaining = 0f;
        currentScale = 1f;
        UpdateOverlay();
    }
}
