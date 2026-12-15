using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Gives a UI Button a springy hover / press feel (and an optional idle pulse).
/// Uses unscaled time so it keeps animating while the game is paused.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float pressScale = 0.93f;
    [SerializeField] private float speed = 18f;

    [Header("Idle pulse (optional)")]
    [SerializeField] private bool idlePulse;
    [SerializeField] private float pulseAmount = 0.03f;
    [SerializeField] private float pulseSpeed = 2.4f;

    private Button button;
    private Vector3 baseScale = Vector3.one;
    private bool hovered;
    private bool pressed;

    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        hovered = false;
        pressed = false;
        transform.localScale = baseScale;
    }

    private void OnDisable()
    {
        transform.localScale = baseScale;
    }

    private void Update()
    {
        float target = 1f;
        if (button != null && button.interactable)
        {
            if (pressed) target = pressScale;
            else if (hovered) target = hoverScale;
            else if (idlePulse) target = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        }

        float current = transform.localScale.x / baseScale.x;
        float next = Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        transform.localScale = baseScale * next;
    }

    public void OnPointerEnter(PointerEventData eventData) { hovered = true; }
    public void OnPointerExit(PointerEventData eventData) { hovered = false; pressed = false; }
    public void OnPointerDown(PointerEventData eventData) { pressed = true; }
    public void OnPointerUp(PointerEventData eventData) { pressed = false; }
}
